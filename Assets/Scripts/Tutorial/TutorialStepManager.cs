using System.Collections.Generic;
using UnityEngine;
using Zenject;


public class TutorialStepManager : MonoBehaviour
{
    //Zenject
    [Inject] private SignalBus signalBus;
    [Inject] private OrderManager orderManager;
    [Inject] private GameManager gameManager;

    //Tutorial Targets
    private Dictionary<TutorialTargetType, List<TutorialCounterTarget>> targetPairs = new();

    [Header("Step Data")]
    [SerializeField] private TutorialStepSO tutorialSteps;
    [SerializeField] private int currentStepIndex = 0;

    [Header("Dialogue")]
    [SerializeField] private DialoguePanelDisplay dialoguePanel;

    [Header("Pointer")]
    [SerializeField] private GuidancePointer pointer;

    [Header("Modules")]
    [SerializeField] private List<ItemInteractionModule> interactionModules;
    [SerializeField] private List<IngredientDispenserModule> ingredientModules;
    [SerializeField] private List<IngredientItem> ingredients;
    [SerializeField] private List<Plate> plates;

    private void SubscribeToEvents()
    {
        signalBus.Subscribe<GamePhaseChangedSignal>(StartTutorial);

        signalBus.Subscribe<OrderDeliveredSignal>(OrderDelivered);

        var list = FindObjectsByType<TutorialCounterTarget>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var target in list)
        {
            if (!targetPairs.TryGetValue(target.TargetType, out List<TutorialCounterTarget> targetList))
            {
                targetList = new();
                targetPairs[target.TargetType] = targetList;
            }

            targetPairs[target.TargetType].Add(target);
        }

        var interactionModules = FindObjectsByType<ItemInteractionModule>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var interactionModule in interactionModules)
        {
            interactionModule.OnItemTransferred += ItemTransfferred;
            this.interactionModules.Add(interactionModule);
        }

        var ingredientModules = FindObjectsByType<IngredientDispenserModule>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var ingredientModule in ingredientModules)
        {
            ingredientModule.OnItemTransferred += ItemTransfferred;
            this.ingredientModules.Add(ingredientModule);
        }

        var ingredients = FindObjectsByType<IngredientItem>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var ingredient in ingredients)
        {
            ingredient.OnItemProcessed += IngredientProcessed;
            this.ingredients.Add(ingredient);
        }

        var plates = FindObjectsByType<Plate>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var plate in plates)
        {
            plate.OnItemAddedToPlate += ItemAddedToPlate;
            this.plates.Add(plate);
        }
    }

    private void UnsubscribeFromEvents()
    {
        signalBus.Unsubscribe<GamePhaseChangedSignal>(StartTutorial);

        signalBus.Unsubscribe<OrderDeliveredSignal>(OrderDelivered);

        foreach (var interaction in interactionModules)
        {
            interaction.OnItemTransferred -= ItemTransfferred;
        }
        interactionModules.Clear();

        foreach (var ingredientModule in ingredientModules)
        {
            ingredientModule.OnItemTransferred -= ItemTransfferred;
        }
        ingredientModules.Clear();

        foreach (var ingredient in ingredients)
        {
            ingredient.OnItemProcessed -= IngredientProcessed;
        }
        ingredients.Clear();

        foreach (var plate in plates)
        {
            plate.OnItemAddedToPlate -= ItemAddedToPlate;
        }
        plates.Clear();
    }

    private void Start()
    {
        SubscribeToEvents();
    }

    private void OnDisable()
    {
        UnsubscribeFromEvents();
    }

    private async void StartTutorial(GamePhaseChangedSignal signal)
    {
        if (signal.Phase != GamePhase.Tutorial) return;
        await dialoguePanel.Open();
        StartStep();
    }

    private void StartStep()
    {
        TutorialStep step = tutorialSteps.Steps[currentStepIndex];

        dialoguePanel.SetDialogue(step.Dialogue);
        pointer.Hide();

        bool showSkipText = step.CompletionCondition == TutorialCompletionCondition.Tap;
        dialoguePanel.ShowSkipText(showSkipText);

        foreach (var targetList in targetPairs.Values)
        {
            foreach (var target in targetList)
            {
                target.SetInteractionsEnabled(false);
            }
        }

        foreach (var allowedTarget in step.AllowedTargets)
        {
            if (targetPairs.TryGetValue(allowedTarget, out List<TutorialCounterTarget> targetList))
            {
                foreach (var target in targetList)
                {
                    target.SetInteractionsEnabled(true);
                }
            }
        }

        if (step.ShowGuidance)
        {
            if (targetPairs.TryGetValue(step.GuidanceType, out List<TutorialCounterTarget> targetList))
            {
                foreach (var target in targetList)
                    pointer.Show(target.transform.position, step.GuidanceIcon);
            }
        }

        if (step.IsOrderSpawnRequired)
        {
            orderManager.SpawnOrder(step.OrderToSpawn);
        }
    }

    private void GetNextStep()
    {
        currentStepIndex++;

        if (currentStepIndex >= tutorialSteps.Steps.Count - 1)
        {
            CompleteTutorial();
            return;
        }

        StartStep();
    }

    private void CompleteTutorial()
    {
        dialoguePanel.Close();

        foreach (var targetList in targetPairs.Values)
        {
            foreach (var target in targetList)
            {
                target.SetInteractionsEnabled(true);
            }
        }

        gameManager.GamePhase = GamePhase.Countdown;

        gameObject.SetActive(false);
    }

    private void ItemTransfferred(IInteractor from, IInteractor to, IPickable pickable)
    {
        TutorialStep step = tutorialSteps.Steps[currentStepIndex];

        if (step.CompletionCondition != TutorialCompletionCondition.GameplayEvent)
            return;
        if (step.GameplayEvent != GameplayEvent.ItemTransferred)
            return;
        if (step.RequiredItem != pickable.ItemType)
            return;

        GetNextStep();
    }

    private void IngredientProcessed(IngredientItem ingredientItem)
    {
        TutorialStep step = tutorialSteps.Steps[currentStepIndex];

        if (step.CompletionCondition != TutorialCompletionCondition.GameplayEvent)
            return;
        if (step.GameplayEvent != GameplayEvent.ItemProcessed)
            return;
        if (step.RequiredItem != ingredientItem.ItemType)
            return;
        if (step.PreparationStage != ingredientItem.PreparationStage)
            return;

        GetNextStep();
    }

    private void ItemAddedToPlate(ContainerItem containerItem, IPickable pickable)
    {
        TutorialStep step = tutorialSteps.Steps[currentStepIndex];

        if (step.CompletionCondition != TutorialCompletionCondition.GameplayEvent)
            return;
        if (step.GameplayEvent != GameplayEvent.ItemAddedToContainer)
            return;
        if (step.RequiredItem != pickable.ItemType)
            return;

        GetNextStep();
    }

    private void OrderDelivered(OrderDeliveredSignal signal)
    {
        TutorialStep step = tutorialSteps.Steps[currentStepIndex];

        if (step.RequiredRecipe != signal.Order.Recipe)
            return;

        GetNextStep();
    }

    public void OnDialogueWindowSkipTap()
    {
        TutorialStep step = tutorialSteps.Steps[currentStepIndex];

        if (step.CompletionCondition != TutorialCompletionCondition.Tap)
            return;
        GetNextStep();
    }
}
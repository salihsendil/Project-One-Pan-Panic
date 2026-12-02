using UnityEngine;


public class TutorialCounterTarget : MonoBehaviour
{
    private IInteractableCounter interactableCounter;

    [Header("Target Type")]
    [SerializeField] private TutorialTargetType tutorialTargetType;

    public TutorialTargetType TargetType { get => tutorialTargetType; }

    private void Awake()
    {
        interactableCounter = GetComponent<IInteractableCounter>();
        if (interactableCounter == null)
            Debug.LogError("Interactable Counter could not found!");
    }

    public void SetInteractionsEnabled(bool isEnable)
    {
        interactableCounter.IsInteractionEnabled = isEnable;
    }
}

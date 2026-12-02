using UnityEngine;
using Zenject;

public class DeliveryModule : MonoBehaviour, IInstantInteractionModule
{
    //References
    [Inject] private OrderManager orderManager;
    [Inject] private AdvancedPoolManager poolManager;
    [Inject] private RecipeMatcher recipeMatcher;

    [SerializeField] private ParticleSystem particle;
    [SerializeField] private FloatingTextController floatingText;

    private void Awake()
    {
        floatingText = GetComponentInChildren<FloatingTextController>();
    }

    public bool TryInteractInstant(IInteractor incomingInteractor)
    {
        if (!incomingInteractor.HasItem) return false;

        if (!incomingInteractor.GetItem.Transform.TryGetComponent(out Plate plate))
        {
            floatingText.Show("!!!!");
            return false;
        }

        if (recipeMatcher.TryGetRecipeMatch(plate.GetItems, out RecipeSO recipe))
        {
            if (orderManager.TryCompleteOrder(recipe))
            {
                incomingInteractor.RemoveItem();
                poolManager.Despawn(plate);
                particle?.Play(true);
                return true;
            }
        }

        floatingText.Show("Wrong Order!");
        return false;
    }
}

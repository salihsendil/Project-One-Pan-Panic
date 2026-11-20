using UnityEngine;
using Zenject;

public class GameUIController : MonoBehaviour
{
    [Inject] private SignalBus signalBus;

    private void Awake()
    {
        //animate game ui at the start
    }


}

using System.Collections;
using Unity.Cinemachine;
using UnityEngine;
using Zenject;


// This class smoothly moves the MainCam when the game starts.
// It requires a CinemachineCamera.


public class CameraTransitionController : MonoBehaviour
{
    [Inject] private SignalBus signalBus;

    private Coroutine blendCoroutine;

    [SerializeField] private CinemachineBrain brain;
    [SerializeField] private CinemachineCamera introCam;
    [SerializeField] private CinemachineCamera mainCam;

    [SerializeField] private int introCameraPriority = 5;
    [SerializeField] private int mainCameraPriority = 10;

    private void OnEnable()
    {
        signalBus.Subscribe<GamePhaseChangedSignal>(StartBlending);
    }

    private void OnDisable()
    {
        signalBus.Unsubscribe<GamePhaseChangedSignal>(StartBlending);
    }

    private void StartBlending(GamePhaseChangedSignal signal)
    {
        if (signal.Phase != GamePhase.Preparation) return;

        introCam.Priority = introCameraPriority;
        mainCam.Priority = mainCameraPriority;

        if (brain == null) return;

        if (blendCoroutine != null) return;

        blendCoroutine = StartCoroutine(BlendCameras());
    }

    private IEnumerator BlendCameras()
    {
        yield return null;

        while (brain.ActiveBlend != null)
        {
            yield return null;
        }

        yield return null;
        introCam.gameObject.SetActive(false);

        blendCoroutine = null;
    }

}

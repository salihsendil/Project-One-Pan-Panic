using UnityEngine;

public class KillZone : MonoBehaviour
{
    [SerializeField] private KillRecoveryService recoveryService;

    private void Awake()
    {
        recoveryService = FindFirstObjectByType<KillRecoveryService>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (recoveryService == null) return;

        if (!other.TryGetComponent(out PlayerController player)) return;
        recoveryService.Recover(player);
    }
}

using UnityEngine;

public class PlayerPlatformHandler : MonoBehaviour
{
    [Header("SphereCast")]
    [SerializeField] private Vector3 startOffset = new(0f, 0.3f, 0f);
    [SerializeField] private float sphereRadius = 0.1f;
    [SerializeField] private float sphereLength = 0.3f;
    [SerializeField] private LayerMask layerMask;

    private IMoveablePlatform currentPlatform;

    public IMoveablePlatform CurrentPlatform => currentPlatform;


    private void FixedUpdate()
    {
        if (Physics.SphereCast(transform.position + startOffset, sphereRadius, Vector3.down, out RaycastHit hit, sphereLength))
        {
            if (hit.collider.TryGetComponent(out IMoveablePlatform platform))
                currentPlatform = platform;
            else
                currentPlatform = null;
        }

        else
            currentPlatform = null;
    }


    private void OnDrawGizmos()
    {
        Vector3 origin = transform.position + startOffset;
        Vector3 direction = Vector3.down;
        Vector3 endPoint = origin + direction * sphereLength;

        Gizmos.color = Color.green;

        // Baþlangýç küresi
        Gizmos.DrawWireSphere(origin, sphereRadius);

        // Bitiþ küresi
        Gizmos.DrawWireSphere(endPoint, sphereRadius);

        // Cast doðrultusu
        Gizmos.DrawLine(
            origin + Vector3.right * sphereRadius,
            endPoint + Vector3.right * sphereRadius
        );

        Gizmos.DrawLine(
            origin - Vector3.right * sphereRadius,
            endPoint - Vector3.right * sphereRadius
        );

        Gizmos.DrawLine(
            origin + Vector3.forward * sphereRadius,
            endPoint + Vector3.forward * sphereRadius
        );

        Gizmos.DrawLine(
            origin - Vector3.forward * sphereRadius,
            endPoint - Vector3.forward * sphereRadius
        );
    }
}

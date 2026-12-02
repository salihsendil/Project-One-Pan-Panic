using DG.Tweening;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class RotatingPlatform : MonoBehaviour, IMoveablePlatform
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;

    [Header("Rotation Settings")]
    [SerializeField] private float rotationAmount = 90f;
    [SerializeField] private float rotationDelay = 3f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float rotationThreshold = 1f;

    [Header("Shake Settings")]
    [SerializeField] private Transform visualTransform; //For Tween Only!!
    [SerializeField] private float shakeDuration = 3f;
    [SerializeField] private float shakeStrength = 0.1f;
    [SerializeField] private int shakeVibrato = 100;
    [SerializeField] private float shakeRandomness = 90f;

    private WaitForSeconds delay;
    private WaitForFixedUpdate waitForFixedUpdate;
    private Tween shakeTween;
    private Coroutine rotationCoroutine;


    public Vector3 GetPointVelocity(Vector3 worldPos)
    {
        return rb.GetPointVelocity(worldPos);
    }


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (visualTransform != null)
            shakeTween = visualTransform.DOShakePosition(
                shakeDuration,
                shakeStrength,
                shakeVibrato,
                shakeRandomness).SetAutoKill(false).Pause();

        delay = new(rotationDelay);
        waitForFixedUpdate = new();
        rotationCoroutine = StartCoroutine(RotatePlatform());
    }

    private void OnDestroy()
    {
        if (visualTransform != null)
            shakeTween?.Kill();

        if (rotationCoroutine != null)
        {
            StopCoroutine(rotationCoroutine);
            rotationCoroutine = null;
        }
    }

    private IEnumerator RotatePlatform()
    {
        while (true)
        {
            yield return delay;

            float targetYAngle = rb.rotation.eulerAngles.y + rotationAmount;

            if (visualTransform != null)
                shakeTween.Restart();

            while (Mathf.Abs(Mathf.DeltaAngle(rb.rotation.eulerAngles.y, targetYAngle)) > rotationThreshold)
            {
                float currentY = rb.rotation.eulerAngles.y;
                float nextY = Mathf.MoveTowardsAngle(currentY, targetYAngle, rotationSpeed * Time.fixedDeltaTime);

                Quaternion targetRot = Quaternion.Euler(rb.rotation.eulerAngles.x, nextY, rb.rotation.eulerAngles.z);
                rb.MoveRotation(targetRot);

                yield return waitForFixedUpdate;
            }

            rb.MoveRotation(Quaternion.Euler(rb.rotation.eulerAngles.x, targetYAngle, rb.rotation.eulerAngles.z));
        }
    }


}
using UnityEngine;
using Zenject;

// It needs InputHandler.cs. It has integrated gravity, jump, and rotation.
// Gravity depends on whether the character is on the ground or in the air.

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [Header("Debug")]
    [ReadOnly] [SerializeField] private Vector3 velocity;
    [ReadOnly] [SerializeField] private float magnitude;
    [ReadOnly] [SerializeField] private Vector3 previousPosition;
    [ReadOnly] [SerializeField] private float actualSpeed;




    [Inject] private InputHandler inputHandler;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private PlayerPlatformHandler platformHandler;

    [Header("Movement")]
    [SerializeField] private Vector3 movementVector;
    [SerializeField] private float baseSpeed = 3.5f;
    [SerializeField] private float currentSpeed;

    [Header("Sprint")]
    [SerializeField] private bool canSprint = true;
    [SerializeField] private bool isSprinting = false;
    [SerializeField] private float sprintSpeed = 6f;
    [SerializeField] private float sprintDeacceleration = 15f;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 15f;

    [Header("References")]
    [SerializeField] private Vector3 initialSize;

    public Vector3 InitialSize => initialSize;


    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        platformHandler = GetComponent<PlayerPlatformHandler>();
        currentSpeed = baseSpeed;
        initialSize = transform.localScale;
    }

    private void OnEnable()
    {
        inputHandler.OnSprintPerformed += HandleSprint;
    }

    private void OnDisable()
    {
        inputHandler.OnSprintPerformed -= HandleSprint;
    }

    private void FixedUpdate()
    {
        HandleRotation();
        HandleMovement();

        UpdateSprintDeceleration();
    }

    private void HandleMovement()
    {
        movementVector = ConvertInputToMovementVector(inputHandler.InputVector);

        Vector3 velocity = rb.linearVelocity;
        velocity.x = movementVector.x * currentSpeed;
        velocity.z = movementVector.z * currentSpeed;

        if (platformHandler.CurrentPlatform != null)
            velocity += platformHandler.CurrentPlatform.GetPointVelocity(rb.position);


        this.velocity = velocity;
        magnitude = velocity.magnitude;

        Vector3 displacement = rb.position - previousPosition;
        actualSpeed = displacement.magnitude / Time.fixedDeltaTime;

        previousPosition = rb.position;

        rb.linearVelocity = velocity;
    }


    private void HandleRotation()
    {
        if (movementVector == Vector3.zero) return;

        Quaternion lookAt = Quaternion.LookRotation(movementVector, Vector3.up);
        Quaternion targetLook = Quaternion.Slerp(rb.rotation, lookAt, Time.fixedDeltaTime * rotationSpeed);

        rb.MoveRotation(targetLook);
    }

    private void HandleSprint()
    {
        if (canSprint && !isSprinting)
        {
            Sprint();
        }
    }

    private void Sprint()
    {
        if (!canSprint) return;

        canSprint = false;
        isSprinting = true;
        currentSpeed = sprintSpeed;
    }

    private void UpdateSprintDeceleration()
    {
        if (isSprinting)
        {
            if (currentSpeed > baseSpeed)
            {
                currentSpeed -= Time.fixedDeltaTime * sprintDeacceleration;
                currentSpeed = Mathf.Max(baseSpeed, currentSpeed);
                return;
            }

            currentSpeed = baseSpeed;
            isSprinting = false;
            canSprint = true;
        }
    }

    private Vector3 ConvertInputToMovementVector(Vector2 input)
    {
        return new Vector3(input.x, 0f, input.y).normalized;
    }

    public void EnableGravity(bool isEnabled)
    {
        rb.isKinematic = !isEnabled;
    }
}
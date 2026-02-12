using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public class PlayerMovement : MonoBehaviour
{
    private PlayerInput playerInput;
    private InputAction moveAction;
    private Rigidbody rb;

    private Vector2 input;
    private Vector3 moveDirection;

    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 100f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();
        moveAction = playerInput.actions.FindAction("Move");

        // Prevent physics from rotating the player
        rb.freezeRotation = true;
    }

    void Update()
    {
        // Read input every frame
        input = moveAction.ReadValue<Vector2>();

        // Convert input to world-space movement
        moveDirection = new Vector3(input.x, 0f, input.y);

        // Rotate ONLY if the player is actually moving
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(-moveDirection);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveSpeed * moveDirection;
    }
}

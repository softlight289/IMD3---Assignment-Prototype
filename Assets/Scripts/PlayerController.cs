using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpForce = 2f;
    [SerializeField] private float gravity = -9.81f;
    
    [Header("Climbing")]
    [SerializeField] private float climbSpeed = 3f;
    
    [Header("Shake Mechanic")]
    [SerializeField] private int jumpsRequiredToShake = 3;
    
    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;
    private bool isOnLadder = false;
    private bool isLatched = false;
    private int jumpCount = 0;
    private Vector3 startPosition;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        startPosition = transform.position; 
    }

    void Update()
    {
        HandleMovement();
        HandleJump();
    }

    void HandleMovement()
    {
        isGrounded = characterController.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f; 

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move;
        if (isOnLadder)
        {
            move = transform.up * z; // W/S moves Up/Down
            velocity.y = 0f;
        }
        else
        {
            move = transform.right * x + transform.forward * z;
            velocity.y += gravity * Time.deltaTime;
        }

        float currentSpeed = (Input.GetKey(KeyCode.LeftShift) && !isOnLadder) ? sprintSpeed : walkSpeed;
        if (isLatched) currentSpeed *= 0.5f; // Slow down if enemy attached

        characterController.Move(move * currentSpeed * Time.deltaTime);
        characterController.Move(velocity * Time.deltaTime);
    }

    void HandleJump()
    {
        if (Input.GetButtonDown("Jump"))
        {
            if (isGrounded && !isOnLadder)
            {
                velocity.y = Mathf.Sqrt(jumpForce * -2f * gravity);
            }

            if (isLatched)
            {
                jumpCount++;
                Debug.Log($"Shake: {jumpCount}/{jumpsRequiredToShake}");
                if (jumpCount >= jumpsRequiredToShake)
                {
                    isLatched = false; // Enemy script will detect this and detach
                    jumpCount = 0;
                }
            }
        }
    }

    // --- Ladder Logic ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ladder")) isOnLadder = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ladder")) isOnLadder = false;
    }

    // --- Enemy Interaction ---
    public void LatchEnemy()
    {
        isLatched = true;
        jumpCount = 0;
    }
    public bool IsLatched() => isLatched; // Helper for EnemyAI

    public void Respawn()
    {
        Debug.Log("Player Died. Respawning...");
        characterController.enabled = false; // Must disable to teleport
        transform.position = startPosition;
        characterController.enabled = true;
        
        isLatched = false;
        jumpCount = 0;
        velocity = Vector3.zero;
    }
}

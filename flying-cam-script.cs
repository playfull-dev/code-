using UnityEngine;

public class FlyingCamera : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float sprintMultiplier = 2f;
    public float smoothness = 5f;

    [Header("Mouse Look Settings")]
    public float mouseSensitivity = 2f;
    public bool invertY = false;

    private Vector3 targetVelocity;
    private float cameraPitch = 0f;

    void Start()
    {
        // Lock and hide cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        HandleMouseLook();
        HandleMovement();
        
        // Press Escape to unlock cursor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    void HandleMouseLook()
    {
        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Rotate camera vertically (pitch)
        cameraPitch -= invertY ? -mouseY : mouseY;
        cameraPitch = Mathf.Clamp(cameraPitch, -90f, 90f);

        // Apply rotations
        transform.localRotation = Quaternion.Euler(cameraPitch, transform.localEulerAngles.y + mouseX, 0f);
    }

    void HandleMovement()
    {
        // Get input
        float horizontal = Input.GetAxisRaw("Horizontal"); // A/D
        float vertical = Input.GetAxisRaw("Vertical");     // W/S
        float upDown = 0f;

        // Q and E for up/down movement
        if (Input.GetKey(KeyCode.E)) upDown = 1f;
        if (Input.GetKey(KeyCode.Q)) upDown = -1f;

        // Calculate movement direction relative to camera
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;
        Vector3 up = transform.up;

        Vector3 moveDirection = (forward * vertical + right * horizontal + up * upDown).normalized;

        // Apply sprint
        float currentSpeed = moveSpeed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed *= sprintMultiplier;
        }

        // Set target velocity
        targetVelocity = moveDirection * currentSpeed;

        // Smoothly move camera
        transform.position += targetVelocity * Time.deltaTime;
    }
}
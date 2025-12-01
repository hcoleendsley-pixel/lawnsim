using UnityEngine;

/// <summary>
/// First-person controller for immersive lawn care simulation.
/// Handles movement, camera look, and ground detection.
/// Designed for mobile (touch) and desktop (keyboard/mouse) input.
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 3f;
    [SerializeField] private float runSpeed = 6f;
    [SerializeField] private float gravity = -9.81f;
    
    [Header("Camera Settings")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float touchSensitivity = 0.5f;
    [SerializeField] private float minVerticalAngle = -80f;
    [SerializeField] private float maxVerticalAngle = 80f;
    
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.2f;
    [SerializeField] private LayerMask groundMask;
    
    // Internal state
    private CharacterController controller;
    private Vector3 velocity;
    private float verticalRotation = 0f;
    private bool isGrounded;
    private bool isMobileInput;
    
    // Mobile touch tracking
    private int lookTouchId = -1;
    private int moveTouchId = -1;
    private Vector2 lookTouchStart;
    private Vector2 moveTouchStart;
    
    // Events for other systems to hook into
    public System.Action<Vector3> OnPlayerMoved;
    public System.Action<bool> OnRunningChanged;
    
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        
        // Auto-find camera if not assigned
        if (cameraTransform == null)
        {
            cameraTransform = GetComponentInChildren<Camera>()?.transform;
        }
        
        // Detect platform
        isMobileInput = Application.platform == RuntimePlatform.Android ||
                        Application.platform == RuntimePlatform.IPhonePlayer;
    }
    
    private void Start()
    {
        // Lock cursor on desktop
        if (!isMobileInput)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    
    private void Update()
    {
        CheckGrounded();
        
        if (isMobileInput)
        {
            HandleMobileInput();
        }
        else
        {
            HandleDesktopInput();
        }
        
        ApplyGravity();
    }
    
    private void CheckGrounded()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);
        }
        else
        {
            isGrounded = controller.isGrounded;
        }
        
        // Reset downward velocity when grounded
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Small downward force to keep grounded
        }
    }
    
    private void HandleDesktopInput()
    {
        // Camera look with mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        ApplyLook(mouseX, mouseY);
        
        // Movement with WASD
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool isRunning = Input.GetKey(KeyCode.LeftShift);
        
        ApplyMovement(horizontal, vertical, isRunning);
    }
    
    private void HandleMobileInput()
    {
        // Process all active touches
        foreach (Touch touch in Input.touches)
        {
            // Right half of screen = look
            // Left half of screen = move
            bool isRightSide = touch.position.x > Screen.width * 0.5f;
            
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (isRightSide && lookTouchId == -1)
                    {
                        lookTouchId = touch.fingerId;
                        lookTouchStart = touch.position;
                    }
                    else if (!isRightSide && moveTouchId == -1)
                    {
                        moveTouchId = touch.fingerId;
                        moveTouchStart = touch.position;
                    }
                    break;
                    
                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (touch.fingerId == lookTouchId)
                    {
                        Vector2 delta = touch.deltaPosition * touchSensitivity;
                        ApplyLook(delta.x, delta.y);
                    }
                    else if (touch.fingerId == moveTouchId)
                    {
                        Vector2 offset = touch.position - moveTouchStart;
                        float maxOffset = Screen.width * 0.1f; // Virtual joystick radius
                        
                        float horizontal = Mathf.Clamp(offset.x / maxOffset, -1f, 1f);
                        float vertical = Mathf.Clamp(offset.y / maxOffset, -1f, 1f);
                        
                        // Run if pushed far enough
                        bool isRunning = offset.magnitude > maxOffset * 0.8f;
                        ApplyMovement(horizontal, vertical, isRunning);
                    }
                    break;
                    
                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (touch.fingerId == lookTouchId)
                    {
                        lookTouchId = -1;
                    }
                    else if (touch.fingerId == moveTouchId)
                    {
                        moveTouchId = -1;
                    }
                    break;
            }
        }
        
        // Stop movement if no move touch active
        if (moveTouchId == -1)
        {
            ApplyMovement(0, 0, false);
        }
    }
    
    private void ApplyLook(float deltaX, float deltaY)
    {
        // Horizontal rotation - rotate the player body
        transform.Rotate(Vector3.up * deltaX);
        
        // Vertical rotation - rotate only the camera
        verticalRotation -= deltaY;
        verticalRotation = Mathf.Clamp(verticalRotation, minVerticalAngle, maxVerticalAngle);
        
        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
        }
    }
    
    private void ApplyMovement(float horizontal, float vertical, bool isRunning)
    {
        // Calculate movement direction relative to player facing
        Vector3 moveDirection = transform.right * horizontal + transform.forward * vertical;
        
        // Apply speed
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        Vector3 movement = moveDirection * currentSpeed * Time.deltaTime;
        
        controller.Move(movement);
        
        // Notify listeners
        if (movement.magnitude > 0.001f)
        {
            OnPlayerMoved?.Invoke(transform.position);
        }
        
        OnRunningChanged?.Invoke(isRunning && movement.magnitude > 0.001f);
    }
    
    private void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }
    
    /// <summary>
    /// Get the point the player is looking at on the ground.
    /// Used by interaction system to determine which lawn tile is targeted.
    /// </summary>
    public bool GetLookPoint(out Vector3 point, out GameObject hitObject, float maxDistance = 10f)
    {
        point = Vector3.zero;
        hitObject = null;
        
        if (cameraTransform == null) return false;
        
        Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
        
        if (Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            point = hit.point;
            hitObject = hit.collider.gameObject;
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// Toggle cursor lock (useful for UI menus)
    /// </summary>
    public void SetCursorLock(bool locked)
    {
        if (!isMobileInput)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }
    }
}

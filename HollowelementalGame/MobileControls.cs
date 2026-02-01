using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class MobileControls : MonoBehaviour, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Virtual Joystick")]
    public RectTransform joystickBackground;
    public RectTransform joystickHandle;
    public float joystickRange = 50f;
    
    [Header("Action Buttons")]
    public Button jumpButton;
    public Button attackButton;
    public Button dashButton;
    
    [Header("Settings")]
    public bool showOnMobile = true;
    public bool hideOnDesktop = true;
    public float inputSensitivity = 1f;
    
    // Input values
    public static Vector2 MoveInput { get; private set; }
    public static bool JumpPressed { get; private set; }
    public static bool AttackPressed { get; private set; }
    public static bool DashPressed { get; private set; }
    
    private Vector2 joystickCenter;
    private bool isDragging = false;
    private Canvas canvas;
    private PlayerController playerController;
    
    void Start()
    {
        canvas = GetComponentInParent<Canvas>();
        playerController = FindObjectOfType<PlayerController>();
        
        // Set up joystick
        if (joystickBackground != null)
        {
            joystickCenter = joystickBackground.anchoredPosition;
        }
        
        // Set up button listeners
        if (jumpButton != null)
        {
            jumpButton.onClick.AddListener(OnJumpPressed);
        }
        
        if (attackButton != null)
        {
            attackButton.onClick.AddListener(OnAttackPressed);
        }
        
        if (dashButton != null)
        {
            dashButton.onClick.AddListener(OnDashPressed);
        }
        
        // Show/hide based on platform
        SetupPlatformVisibility();
    }
    
    void Update()
    {
        // Reset button presses each frame
        JumpPressed = false;
        AttackPressed = false;
        DashPressed = false;
        
        // Handle desktop input as fallback
        if (!Application.isMobilePlatform)
        {
            HandleDesktopInput();
        }
    }
    
    void SetupPlatformVisibility()
    {
        bool shouldShow = Application.isMobilePlatform ? showOnMobile : !hideOnDesktop;
        
        if (canvas != null)
        {
            canvas.gameObject.SetActive(shouldShow);
        }
        else
        {
            gameObject.SetActive(shouldShow);
        }
    }
    
    void HandleDesktopInput()
    {
        // Fallback to keyboard input on desktop
        float horizontal = Input.GetAxisRaw("Horizontal");
        MoveInput = new Vector2(horizontal, 0) * inputSensitivity;
        
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W))
        {
            JumpPressed = true;
        }
        
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.X))
        {
            AttackPressed = true;
        }
        
        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.E))
        {
            DashPressed = true;
        }
    }
    
    // Virtual Joystick Implementation
    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        OnDrag(eventData);
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || joystickBackground == null || joystickHandle == null)
            return;
        
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            joystickBackground, 
            eventData.position, 
            canvas.worldCamera, 
            out localPoint
        );
        
        // Clamp to joystick range
        Vector2 inputVector = Vector2.ClampMagnitude(localPoint, joystickRange);
        
        // Update handle position
        joystickHandle.anchoredPosition = inputVector;
        
        // Calculate input value
        MoveInput = inputVector / joystickRange * inputSensitivity;
    }
    
    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        
        // Reset joystick
        if (joystickHandle != null)
        {
            joystickHandle.anchoredPosition = Vector2.zero;
        }
        
        MoveInput = Vector2.zero;
    }
    
    // Button Event Handlers
    void OnJumpPressed()
    {
        JumpPressed = true;
    }
    
    void OnAttackPressed()
    {
        AttackPressed = true;
    }
    
    void OnDashPressed()
    {
        DashPressed = true;
    }
    
    // Public methods for external access
    public static float GetHorizontalInput()
    {
        return MoveInput.x;
    }
    
    public static bool GetJumpInput()
    {
        return JumpPressed;
    }
    
    public static bool GetAttackInput()
    {
        return AttackPressed;
    }
    
    public static bool GetDashInput()
    {
        return DashPressed;
    }
    
    // Method to create UI elements programmatically if needed
    public void SetupMobileUI()
    {
        // This can be called to set up UI elements at runtime
        // Useful for dynamic UI creation
    }
    
    void OnDrawGizmos()
    {
        // Draw joystick range in editor
        if (joystickBackground != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCircle(joystickBackground.position, joystickRange);
        }
    }
}

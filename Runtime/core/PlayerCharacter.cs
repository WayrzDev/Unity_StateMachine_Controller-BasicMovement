using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerCharacter : MonoBehaviour
{
    [Header("Movement Variables")]
    public float maxSpeed = 30f;
    public AnimationCurve desiredMoveSpeedCurve;
    public AnimationCurve inAirMoveSpeedCurve;
    public float hitGroundCooldown = 0.2f;
    public float bunnyHopSpeedIncrement = 3f;
    public bool autoBunnyHop = false;
    
    [Header("Slope Variables")]
    public float maxSlopeAngle = 65f;
    public float slopeForce = 8f; // Nova variável para força nas rampas
    public float slopeForceRayLength = 2f; // Comprimento do ray para detectar rampas
    
    [Header("Height Variables")]
    public float baseHeight = 2f;
    public float heightChangeSpeed = 10f;
    
    [Header("Crouch Variables")]
    public float crouchSpeed = 5f;
    public float crouchAccel = 7f;
    public float crouchDeccel = 7f;
    public float crouchHeight = 1.2f;
    public bool continuousCrouch = false;
    
    [Header("Walk Variables")]
    public float walkSpeed = 8f;
    public float walkAccel = 8f;
    public float walkDeccel = 8f;
    
    [Header("Run Variables")]
    public float runSpeed = 12f;
    public float runAccel = 5f;
    public float runDeccel = 5f;
    public bool continuousRun = false;
    
    [Header("Jump Variables")]
    public float jumpHeight = 2f;
    public float jumpTimeToPeak = 0.3f;
    public float jumpTimeToFall = 0.24f;
    public float jumpCooldown = 0.2f;
    public int nbJumpsInAirAllowed = 1;
    public float coyoteJumpCooldown = 0.3f;
    public float inAirInputMultiplier = 1f;
    
    [Header("Input")]
    public KeyCode runKey = KeyCode.LeftShift;
    public KeyCode crouchKey = KeyCode.LeftControl;
    public KeyCode jumpKey = KeyCode.Space;
    
    // Public properties
    public StateMachine StateMachine { get; private set; }
    public Vector3 Velocity { get; private set; }
    public Vector2 InputDirection { get; private set; }
    public Vector3 MoveDirection { get; private set; }
    public bool IsGrounded { get; private set; }
    public bool IsOnSlope { get; private set; } // Nova propriedade
    public Vector3 SlopeNormal { get; private set; } // Normal da superfície
    
    // Movement variables
    public float MoveSpeed { get; set; }
    public float MoveAccel { get; set; }
    public float MoveDeccel { get; set; }
    public float DesiredMoveSpeed { get; set; }
    
    // Jump variables
    public float JumpVelocity { get; private set; }
    public float JumpCooldownTimer { get; set; }
    public int JumpsRemaining { get; set; }
    public float CoyoteJumpTimer { get; set; }
    public bool JumpBuffered { get; set; }
    public bool CoyoteJumpActive { get; set; }
    
    // Gravity
    public float JumpGravity { get; private set; }
    public float FallGravity { get; private set; }
    
    // References
    public string WalkOrRun { get; set; } = "WalkState";
    
    // Internal variables
    private CharacterController controller;
    private Transform cameraHolder;
    private Vector3 lastFramePosition;
    private Vector3 lastFrameVelocity;
    private bool wasGrounded;
    private float hitGroundTimer;
    
    // Reference values
    private float hitGroundCooldownRef;
    public float jumpCooldownRef;
    private int nbJumpsInAirAllowedRef;
    private float coyoteJumpCooldownRef;
    
    void Start()
    {
        controller = GetComponent<CharacterController>();
        StateMachine = GetComponent<StateMachine>();
        cameraHolder = GetComponentInChildren<CameraController>().transform;
        
        // Set slope limit on CharacterController
        controller.slopeLimit = maxSlopeAngle;
        
        // Calculate jump physics
        JumpVelocity = (2f * jumpHeight) / jumpTimeToPeak;
        JumpGravity = (-2f * jumpHeight) / (jumpTimeToPeak * jumpTimeToPeak);
        FallGravity = (-2f * jumpHeight) / (jumpTimeToFall * jumpTimeToFall);
        
        // Set initial movement values
        MoveSpeed = walkSpeed;
        MoveAccel = walkAccel;
        MoveDeccel = walkDeccel;
        
        // Store reference values
        hitGroundCooldownRef = hitGroundCooldown;
        jumpCooldownRef = jumpCooldown;
        nbJumpsInAirAllowedRef = nbJumpsInAirAllowed;
        coyoteJumpCooldownRef = coyoteJumpCooldown;
        
        // Initialize values
        JumpsRemaining = nbJumpsInAirAllowed;
        CoyoteJumpTimer = coyoteJumpCooldown;
    }
    
    void Update()
    {
        UpdatePhysicsProperties();
        HandleInput();
    }
    
    void FixedUpdate()
    {
        // Update slope information before movement
        CheckSlope();
        
        // Apply movement
        controller.Move(Velocity * Time.fixedDeltaTime);
        
        // Update grounded state after movement
        bool wasGroundedBefore = IsGrounded;
        UpdateGroundedState();
        
        // Only trigger ground state changes if there's a significant change
        if (!wasGroundedBefore && IsGrounded)
        {
            // Just landed
            hitGroundTimer = hitGroundCooldownRef;
            JumpsRemaining = nbJumpsInAirAllowedRef;
            CoyoteJumpTimer = coyoteJumpCooldownRef;
        }
    }
    
    void CheckSlope()
    {
        // Reset slope information
        IsOnSlope = false;
        SlopeNormal = Vector3.up;
        
        // Cast a ray downward to detect slopes
        RaycastHit hit;
        Vector3 rayOrigin = transform.position + Vector3.up * 0.1f;
        
        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, slopeForceRayLength))
        {
            float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
            
            if (slopeAngle > 0.1f && slopeAngle <= maxSlopeAngle)
            {
                IsOnSlope = true;
                SlopeNormal = hit.normal;
            }
        }
    }
    
    void UpdatePhysicsProperties()
    {
        lastFramePosition = transform.position;
        lastFrameVelocity = Velocity;
        wasGrounded = IsGrounded;
        
        // Update timers
        if (hitGroundTimer > 0f) hitGroundTimer -= Time.deltaTime;
        if (JumpCooldownTimer > 0f) JumpCooldownTimer -= Time.deltaTime;
        if (CoyoteJumpTimer > 0f && !IsGrounded) CoyoteJumpTimer -= Time.deltaTime;
    }
    
    void HandleInput()
    {
        // Get input direction
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        InputDirection = new Vector2(horizontal, vertical);
        
        // Calculate move direction relative to camera
        MoveDirection = (cameraHolder.right * InputDirection.x + cameraHolder.forward * InputDirection.y).normalized;
    }
    
    void UpdateGroundedState()
    {
        IsGrounded = controller.isGrounded;
    }
    
    [Header("Debug Info")]
    public float currentSlopeAngle = 0f;
    public bool isOnFlatGround = false;
    
    public void ApplyGravity()
    {
        Vector3 newVelocity = Velocity;
        
        // Verificar se está perto do chão mesmo quando controller.isGrounded = false
        bool nearGround = false;
        if (!IsGrounded)
        {
            if (Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit, controller.height / 2f + 0.2f))
            {
                IsGrounded = true;
                nearGround = true;
            }
        }
        else
        {
            nearGround = true;
        }
        
        if (!IsGrounded && !nearGround)
        {
            // Definitivamente no ar
            float gravity = newVelocity.y >= 0f ? JumpGravity : FallGravity;
            newVelocity.y += gravity * Time.fixedDeltaTime;
            currentSlopeAngle = 0f;
            isOnFlatGround = false;
        }
        else
        {
            // No chão ou muito perto dele
            // Verificar se está realmente parado (sem input E velocidade horizontal baixa)
            float horizontalSpeed = new Vector2(newVelocity.x, newVelocity.z).magnitude;
            bool isReallyStationary = InputDirection.sqrMagnitude < 0.001f && horizontalSpeed < 0.5f;
            
            if (isReallyStationary)
            {
                // Realmente parado → verificar se está em terreno plano ou rampa
                if (Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, out RaycastHit hit, controller.height + 0.3f))
                {
                    float slopeAngle = Vector3.Angle(hit.normal, Vector3.up);
                    currentSlopeAngle = slopeAngle; // Para debug
                    
                    if (slopeAngle < 3f) // Terreno plano
                    {
                        newVelocity.y = 0f; // Zero em terreno plano
                        isOnFlatGround = true;
                    }
                    else
                    {
                        newVelocity.y = -1f; // Força em rampas para manter contato
                        isOnFlatGround = false;
                    }
                }
                else
                {
                    newVelocity.y = 0f; // Fallback para zero
                    currentSlopeAngle = 0f;
                    isOnFlatGround = true;
                }
            }
            else
            {
                // Movendo ou desacelerando → força leve para manter contato
                newVelocity.y = Mathf.Min(newVelocity.y, -0.5f);
                isOnFlatGround = false;
            }
        }
        SetVelocity(newVelocity);
    }
    
    public void SetVelocity(Vector3 velocity)
    {
        Velocity = velocity;
    }
    
    public void UpdateHeight(float targetHeight)
    {
        controller.height = Mathf.Lerp(controller.height, targetHeight, heightChangeSpeed * Time.deltaTime);
    }
    
    // Input check methods
    public bool GetRunInput()
    {
        return continuousRun ? Input.GetKey(runKey) : Input.GetKeyDown(runKey);
    }
    
    public bool GetCrouchInput()
    {
        return continuousCrouch ? Input.GetKeyDown(crouchKey) : Input.GetKey(crouchKey);
    }
    
    public bool GetJumpInput()
    {
        return Input.GetKeyDown(jumpKey);
    }
    
    public bool CanStandUp()
    {
        float standHeight = baseHeight;
        Vector3 capsuleTop = transform.position + Vector3.up * standHeight;
        return !Physics.CheckSphere(capsuleTop, controller.radius);
    }
}
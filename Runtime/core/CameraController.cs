using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Camera Variables")]
    public float xAxisSensitivity = 0.05f;
    public float yAxisSensitivity = 0.05f;
    public float maxUpAngleView = -90f;
    public float maxDownAngleView = 90f;
    
    [Header("FOV Variables")]
    public float startFOV = 90f;
    public float runFOV = 100f;
    public float fovTransitionSpeed = 6.2f;
    
    [Header("Movement Changes Variables")]
    public float baseCameraLerpSpeed = 8f;
    public float crouchCameraLerpSpeed = 8f;
    public float crouchCameraDepth = -0.6f;
    
    [Header("Camera Bob Variables")]
    private float headBobValue;
    public float runBobFrequency = 0.9f;
    public float runBobAmplitude = 0.2f;
    public float walkBobFrequency = 0.8f;
    public float walkBobAmplitude = 0.1f;
    
    [Header("Camera Tilt Variables")]
    public float camTiltRotationValue = 0.35f;
    public float camTiltRotationSpeed = 2.2f;
    public float onFloorTiltValDivider = 1.6f;
    
    [Header("Mouse Variables")]
    private bool mouseFree = false;
    public KeyCode mouseModeKey = KeyCode.Escape;
    
    private Camera cam;
    private PlayerCharacter playChar;
    private Transform cameraTransform;
    
    void Start()
    {
        cam = GetComponentInChildren<Camera>();
        playChar = GetComponentInParent<PlayerCharacter>();
        cameraTransform = cam.transform;
        
        Cursor.lockState = CursorLockMode.Locked;
        cam.fieldOfView = startFOV;
    }
    
    void Update()
    {
        HandleMouseLook();
        ApplyCameraEffects();
        HandleMouseMode();
    }
    
    void HandleMouseLook()
    {
        if (!mouseFree)
        {
            float mouseX = Input.GetAxis("Mouse X") * xAxisSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * yAxisSensitivity;
            
            // Rotate camera holder on Y axis
            transform.Rotate(Vector3.up * mouseX);
            
            // Rotate camera on X axis with clamping
            cam.transform.Rotate(Vector3.left * mouseY);
            Vector3 eulerAngles = cam.transform.localEulerAngles;
            eulerAngles.x = ClampAngle(eulerAngles.x, maxUpAngleView, maxDownAngleView);
            cam.transform.localEulerAngles = eulerAngles;
        }
    }
    
    void ApplyCameraEffects()
    {
        string currentState = playChar.StateMachine.CurrentStateName;
        
        // Apply different camera modifications based on state
        if (currentState == "Crouch")
        {
            Vector3 pos = transform.localPosition;
            pos.y = Mathf.Lerp(pos.y, 0.715f + crouchCameraDepth, crouchCameraLerpSpeed * Time.deltaTime);
            transform.localPosition = pos;
        }
        else if (currentState == "Run")
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, runFOV, fovTransitionSpeed * Time.deltaTime);
        }
        else if (currentState != "Jump" && currentState != "Inair")
        {
            Vector3 pos = transform.localPosition;
            pos.y = Mathf.Lerp(pos.y, 0.715f, baseCameraLerpSpeed * Time.deltaTime);
            transform.localPosition = pos;
            
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, startFOV, fovTransitionSpeed * Time.deltaTime);
        }
        
        // Apply camera bobbing
        ApplyCameraBob(currentState);
        
        // Apply camera tilt
        ApplyCameraTilt();
    }
    
    void ApplyCameraBob(string currentState)
    {
        if (currentState == "Run")
        {
            headBobValue += Time.deltaTime * playChar.Velocity.magnitude * (playChar.IsGrounded ? 1f : 0f);
            cameraTransform.localPosition = HeadBob(headBobValue, runBobFrequency, runBobAmplitude);
        }
        else if (currentState == "Walk")
        {
            headBobValue += Time.deltaTime * playChar.Velocity.magnitude * (playChar.IsGrounded ? 1f : 0f);
            cameraTransform.localPosition = HeadBob(headBobValue, walkBobFrequency, walkBobAmplitude);
        }
        else
        {
            headBobValue = 0f;
        }
    }
    
    Vector3 HeadBob(float time, float frequency, float amplitude)
    {
        Vector3 pos = Vector3.zero;
        pos.y = Mathf.Sin(time * frequency) * amplitude;
        pos.x = Mathf.Cos(time * frequency / 4f) * amplitude;
        return pos;
    }
    
    void ApplyCameraTilt()
    {
        float tiltAmount = playChar.IsGrounded ? camTiltRotationValue : camTiltRotationValue / onFloorTiltValDivider;
        float targetTilt = -playChar.InputDirection.x * tiltAmount;
        
        Vector3 eulerAngles = transform.localEulerAngles;
        eulerAngles.z = Mathf.LerpAngle(eulerAngles.z, targetTilt, camTiltRotationSpeed * Time.deltaTime);
        transform.localEulerAngles = eulerAngles;
    }
    
    void HandleMouseMode()
    {
        if (Input.GetKeyDown(mouseModeKey))
        {
            mouseFree = !mouseFree;
            Cursor.lockState = mouseFree ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }
    
    float ClampAngle(float angle, float min, float max)
    {
        if (angle > 180f) angle -= 360f;
        return Mathf.Clamp(angle, min, max);
    }
}
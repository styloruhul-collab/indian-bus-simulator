using UnityEngine;

/// <summary>
/// INDIAN BUS SIMULATOR - Input Handler
/// Supports: Touch controls, Tilt (accelerometer), On-screen wheel, Bluetooth Gamepad, Keyboard
/// </summary>
public class BusInputHandler : MonoBehaviour
{
    public enum ControlScheme { Touch, Tilt, SteeringWheel, Gamepad, Keyboard }
    public enum SteerType { OnScreenWheel, Tilt, TouchButtons, GamepadStick }

    [Header("=== CONTROL SETTINGS ===")]
    public ControlScheme activeScheme = ControlScheme.Touch;
    public SteerType steerType = SteerType.OnScreenWheel;
    public bool invertTilt = false;

    [Header("=== BUS REFERENCE ===")]
    public BusController bus;

    [Header("=== TOUCH UI (assign from Canvas) ===")]
    public RectTransform steeringWheelRect;  // The visual steering wheel
    public UnityEngine.UI.Slider throttleSlider;   // Gas pedal slider (bottom right)
    public UnityEngine.UI.Slider brakeSlider;      // Brake pedal slider (bottom right)
    public UnityEngine.UI.Button clutchBtn;
    public UnityEngine.UI.Button hornBtn;
    public UnityEngine.UI.Button headlightBtn;
    public UnityEngine.UI.Button indicatorLeftBtn;
    public UnityEngine.UI.Button indicatorRightBtn;
    public UnityEngine.UI.Button hazardBtn;
    public UnityEngine.UI.Button doorOpenBtn;
    public UnityEngine.UI.Button doorCloseBtn;
    public UnityEngine.UI.Button wiperBtn;
    public UnityEngine.UI.Button gearUpBtn;
    public UnityEngine.UI.Button gearDownBtn;
    public UnityEngine.UI.Button engineBtn;
    public UnityEngine.UI.Button cameraBtn;

    // Touch state
    private bool touchingWheel = false;
    private float wheelStartAngle;
    private float wheelStartPointerAngle;
    private bool clutchHeld = false;

    // Tilt
    private float tiltDeadzone = 0.08f;

    void Start()
    {
        if (bus == null) bus = FindObjectOfType<BusController>();

        // Hook up UI buttons
        if (hornBtn) hornBtn.onClick.AddListener(() => BusHornSystem.Instance?.Honk());
        if (headlightBtn) headlightBtn.onClick.AddListener(() => BusLightSystem.Instance?.ToggleHeadlights());
        if (indicatorLeftBtn) indicatorLeftBtn.onClick.AddListener(() => BusLightSystem.Instance?.IndicatorLeft());
        if (indicatorRightBtn) indicatorRightBtn.onClick.AddListener(() => BusLightSystem.Instance?.IndicatorRight());
        if (hazardBtn) hazardBtn.onClick.AddListener(() => BusLightSystem.Instance?.ToggleHazards());
        if (doorOpenBtn) doorOpenBtn.onClick.AddListener(() => BusDoorController.Instance?.OpenDoors());
        if (doorCloseBtn) doorCloseBtn.onClick.AddListener(() => BusDoorController.Instance?.CloseDoors());
        if (wiperBtn) wiperBtn.onClick.AddListener(() => BusWiperSystem.Instance?.ToggleWipers());
        if (gearUpBtn) gearUpBtn.onClick.AddListener(() => bus?.ShiftUp());
        if (gearDownBtn) gearDownBtn.onClick.AddListener(() => bus?.ShiftDown());
        if (engineBtn) engineBtn.onClick.AddListener(() => { if (bus != null) { if (bus.isEngineOn) bus.StopEngine(); else bus.StartEngine(); } });
        if (cameraBtn) cameraBtn.onClick.AddListener(() => BusCameraRig.Instance?.CycleCamera());
        if (clutchBtn)
        {
            clutchBtn.onClick.AddListener(() => { clutchHeld = !clutchHeld; });
        }
    }

    void Update()
    {
        if (bus == null) return;

        float throttle = 0f, brake = 0f, steer = 0f;

        switch (activeScheme)
        {
            case ControlScheme.Touch:
                ReadTouchControls(out throttle, out brake, out steer);
                break;
            case ControlScheme.Tilt:
                ReadTiltControls(out throttle, out brake, out steer);
                break;
            case ControlScheme.SteeringWheel:
                ReadWheelControls(out throttle, out brake, out steer);
                break;
            case ControlScheme.Gamepad:
                ReadGamepad(out throttle, out brake, out steer);
                break;
            case ControlScheme.Keyboard:
                ReadKeyboard(out throttle, out brake, out steer);
                break;
        }

        bus.throttleInput = Mathf.Clamp01(throttle);
        bus.brakeInput = Mathf.Clamp01(brake);
        bus.steerInput = Mathf.Clamp(steer, -1f, 1f);
        bus.clutchPressed = clutchHeld;

        // Handbrake: double-tap brake while stopped (like real bus)
        if (bus.speedKmh < 2f && brake > 0.9f && bus.handbrakeInput)
        {
            bus.handbrakeInput = true;
        }
    }

    // ========== TOUCH CONTROLS ==========
    void ReadTouchControls(out float throttle, out float brake, out float steer)
    {
        throttle = throttleSlider ? throttleSlider.value : 0f;
        brake = brakeSlider ? brakeSlider.value : 0f;
        steer = 0f;

        // Steering wheel drag
        if (steeringWheelRect != null && Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 localPoint;
                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    steeringWheelRect, touch.position, Camera.main, out localPoint);

                if (touch.phase == TouchPhase.Began && localPoint.magnitude < steeringWheelRect.rect.width * 0.7f)
                {
                    touchingWheel = true;
                    wheelStartAngle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
                }
                else if (touch.phase == TouchPhase.Moved && touchingWheel)
                {
                    float currentAngle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
                    float delta = Mathf.DeltaAngle(wheelStartAngle, currentAngle);
                    steer = Mathf.Clamp(delta / 90f, -1f, 1f); // 90 deg = full lock
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    touchingWheel = false;
                    steer = 0f; // auto-center
                }
            }
        }
        else if (steeringWheelRect == null)
        {
            // Fallback: left/right touch zones
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                if (touch.position.x < Screen.width * 0.4f)
                    steer = -1f;
                else if (touch.position.x > Screen.width * 0.6f)
                    steer = 1f;
            }
        }
    }

    // ========== TILT CONTROLS ==========
    void ReadTiltControls(out float throttle, out float brake, out float steer)
    {
        // Vertical tilt = throttle/brake
        float tiltY = Input.acceleration.y;
        throttle = Mathf.Clamp01(tiltY - 0.15f) * 3f; // tilt forward = gas
        brake = Mathf.Clamp01(-tiltY - 0.15f) * 3f;   // tilt back = brake

        // Horizontal tilt = steering
        float tiltX = Input.acceleration.x;
        if (Mathf.Abs(tiltX) < tiltDeadzone) tiltX = 0f;
        steer = Mathf.Clamp(tiltX * (invertTilt ? -1f : 1f) * 2.5f, -1f, 1f);
    }

    // ========== STEERING WHEEL UI ==========
    void ReadWheelControls(out float throttle, out float brake, out float steer)
    {
        throttle = throttleSlider ? throttleSlider.value : 0f;
        brake = brakeSlider ? brakeSlider.value : 0f;

        // Rotate visual wheel based on drag
        if (steeringWheelRect != null && Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                steeringWheelRect, touch.position, Camera.main, out localPoint);

            float angle = Mathf.Atan2(localPoint.y, localPoint.x) * Mathf.Rad2Deg;
            float zRot = Mathf.Lerp(steeringWheelRect.localEulerAngles.z > 180 ?
                steeringWheelRect.localEulerAngles.z - 360 : steeringWheelRect.localEulerAngles.z,
                -angle, Time.deltaTime * 10f);
            steeringWheelRect.localRotation = Quaternion.Euler(0, 0, zRot);
            steer = Mathf.Clamp(zRot / 180f, -1f, 1f);
        }
        else
        {
            steer = 0f;
            if (steeringWheelRect != null)
                steeringWheelRect.localRotation = Quaternion.Slerp(steeringWheelRect.localRotation, Quaternion.identity, Time.deltaTime * 8f);
        }
    }

    // ========== GAMEPAD ==========
    void ReadGamepad(out float throttle, out float brake, out float steer)
    {
        throttle = Input.GetAxis("Vertical"); // RT/RB or right stick up
        brake = Mathf.Clamp01(-Input.GetAxis("Vertical")); // reverse axis
        steer = Input.GetAxis("Horizontal"); // Left stick or LT/RT

        // Buttons
        if (Input.GetButtonDown("Fire1")) BusHornSystem.Instance?.Honk();       // A = horn
        if (Input.GetButtonDown("Fire2")) BusLightSystem.Instance?.ToggleHeadlights(); // B = lights
        if (Input.GetButtonDown("Fire3")) BusLightSystem.Instance?.IndicatorLeft(); // X = left blinker
        if (Input.GetButtonDown("Fire4")) BusLightSystem.Instance?.IndicatorRight(); // Y = right blinker
        if (Input.GetButtonDown("Jump")) BusCameraRig.Instance?.CycleCamera(); // Space = camera
    }

    // ========== KEYBOARD (for PC testing) ==========
    void ReadKeyboard(out float throttle, out float brake, out float steer)
    {
        throttle = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow) ? 1f : 0f;
        brake = Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow) ? 1f : 0f;
        steer = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow) ? -1f : 0f) +
                (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow) ? 1f : 0f);

        // Keys: H=horn, L=lights, Q/E=blinkers, C=camera, Space=handbrake, R=reverse, 1-6=gears
        if (Input.GetKeyDown(KeyCode.H)) BusHornSystem.Instance?.Honk();
        if (Input.GetKeyDown(KeyCode.L)) BusLightSystem.Instance?.ToggleHeadlights();
        if (Input.GetKeyDown(KeyCode.Q)) BusLightSystem.Instance?.IndicatorLeft();
        if (Input.GetKeyDown(KeyCode.E)) BusLightSystem.Instance?.IndicatorRight();
        if (Input.GetKeyDown(KeyCode.C)) BusCameraRig.Instance?.CycleCamera();
        if (Input.GetKeyDown(KeyCode.Space)) bus.handbrakeInput = !bus.handbrakeInput;
        if (Input.GetKeyDown(KeyCode.R)) bus.SetGear(0); // neutral, then player picks reverse
        for (int i = 1; i <= 6; i++)
            if (Input.GetKeyDown(KeyCode.Alpha0 + i)) bus.SetGear(i);
    }

    // Called by UI slider for gas/brake pedals (if using separate pedal buttons)
    public void SetThrottle(float v) { if (bus) bus.throttleInput = v; }
    public void SetBrake(float v) { if (bus) bus.brakeInput = v; }
    public void SetSteer(float v) { if (bus) bus.steerInput = v; }
}

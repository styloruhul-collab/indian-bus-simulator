using UnityEngine;

/// <summary>
/// INDIAN BUS SIMULATOR - Gyroscope/Tilt Control
/// Real phone tilt steering - tilt left/right to steer, tilt forward/back for gas/brake
/// Uses device gyroscope for smooth, responsive control
/// </summary>
public class GyroControl : MonoBehaviour
{
    public static GyroControl Instance { get; private set; }

    public enum GyroMode { Off, TiltSteer, TiltSteerWithGasBrake, FullGyro }

    [Header("=== GYRO SETTINGS ===")]
    public GyroMode mode = GyroMode.TiltSteerWithGasBrake;
    public bool gyroAvailable = false;
    public float sensitivity = 1.5f;          // steering sensitivity
    public float deadzone = 0.08f;            // ignore small movements
    public float maxTiltAngle = 35f;          // max phone tilt for full steer
    public float smoothing = 8f;              // input smoothing
    public bool invertSteer = false;
    public bool invertThrottle = false;
    public float tiltForwardDeadzone = 0.15f; // for gas/brake

    [Header("=== CALIBRATION ===")]
    public bool autoCalibrate = true;
    public float calibrateDelay = 1.5f;       // seconds after start
    private Quaternion calibrationOffset;
    private bool isCalibrated = false;

    [Header("=== BUS REFERENCE ===")]
    public BusController bus;
    public BusInputHandler inputHandler; // optional - to override input

    [Header("=== UI FEEDBACK ===")]
    public RectTransform tiltIndicator;  // visual showing current tilt
    public UnityEngine.UI.Text gyroStatusText;

    // Runtime
    private float rawSteer;
    private float smoothedSteer;
    private float rawThrottle;
    private float rawBrake;
    private float calibrationTimer;
    private bool gyroEnabled = false;

    // Events
    public System.Action OnCalibrated;
    public System.Action<string> OnGyroStatusChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (bus == null) bus = FindObjectOfType<BusController>();
        if (inputHandler == null) inputHandler = FindObjectOfType<BusInputHandler>();

        InitializeGyro();
    }

    void InitializeGyro()
    {
        // Check if gyroscope is available on device
        gyroAvailable = SystemInfo.supportsGyroscope;

        if (gyroAvailable)
        {
            Input.gyro.enabled = true;
            gyroEnabled = true;
            Debug.Log("Gyroscope initialized successfully");
            OnGyroStatusChanged?.Invoke("Gyroscope: ON ✅");
        }
        else
        {
            // Fall back to accelerometer (tilt)
            Input.accelerationSettlingInterval = 0.02f;
            gyroEnabled = true; // use accelerometer as fallback
            Debug.Log("Gyroscope not available, using accelerometer");
            OnGyroStatusChanged?.Invoke("Accelerometer: ON (no gyro)");
        }

        if (gyroStatusText != null)
            gyroStatusText.text = gyroAvailable ? "Gyro: ✅" : "Tilt: ⚡";

        // Start calibration
        calibrationTimer = 0f;
        isCalibrated = false;
        if (autoCalibrate)
            Invoke(nameof(Calibrate), calibrateDelay);
    }

    void Update()
    {
        if (mode == GyroMode.Off || !gyroEnabled) return;
        if (bus == null) return;

        // Auto-calibrate if needed
        if (autoCalibrate && !isCalibrated)
        {
            calibrationTimer += Time.deltaTime;
            if (calibrationTimer >= calibrateDelay)
                Calibrate();
        }

        ReadGyroInput();
        ApplyInput();
        UpdateTiltIndicator();
    }

    void ReadGyroInput()
    {
        // Get device orientation
        Quaternion deviceRotation;

        if (gyroAvailable && Input.gyro.enabled)
        {
            // Use gyroscope for smooth rotation
            deviceRotation = Input.gyro.attitude;
            // Convert from right-handed to Unity left-handed
            deviceRotation = new Quaternion(deviceRotation.x, deviceRotation.y, -deviceRotation.z, -deviceRotation.w);
        }
        else
        {
            // Fallback: accelerometer tilt
            Vector3 accel = Input.acceleration;
            deviceRotation = Quaternion.LookRotation(-Vector3.forward, accel);
        }

        // Apply calibration offset
        if (isCalibrated)
            deviceRotation = calibrationOffset * deviceRotation;

        // Extract tilt angles
        Vector3 euler = deviceRotation.eulerAngles;
        float pitch = NormalizeAngle(euler.x);  // forward/back tilt
        float roll = NormalizeAngle(euler.z);   // left/right tilt

        // Raw steer input from roll (tilt phone left/right)
        rawSteer = Mathf.Clamp(roll / maxTiltAngle, -1f, 1f);
        if (invertSteer) rawSteer = -rawSteer;

        // Deadzone
        if (Mathf.Abs(rawSteer) < deadzone) rawSteer = 0f;

        // Smooth the input
        smoothedSteer = Mathf.Lerp(smoothedSteer, rawSteer, smoothing * Time.deltaTime);

        // Throttle/Brake from pitch (tilt phone forward/back)
        if (mode == GyroMode.TiltSteerWithGasBrake || mode == GyroMode.FullGyro)
        {
            // Tilt forward = gas, tilt back = brake
            float normalizedPitch = pitch / 30f; // normalize to reasonable range

            if (normalizedPitch > tiltForwardDeadzone)
            {
                rawThrottle = Mathf.Clamp01((normalizedPitch - tiltForwardDeadzone) / (1f - tiltForwardDeadzone));
                rawBrake = 0f;
            }
            else if (normalizedPitch < -tiltForwardDeadzone)
            {
                rawBrake = Mathf.Clamp01((-normalizedPitch - tiltForwardDeadzone) / (1f - tiltForwardDeadzone));
                rawThrottle = 0f;
            }
            else
            {
                rawThrottle = 0f;
                rawBrake = 0f;
            }

            if (invertThrottle)
            {
                float temp = rawThrottle;
                rawThrottle = rawBrake;
                rawBrake = temp;
            }
        }
    }

    float NormalizeAngle(float angle)
    {
        if (angle > 180f) angle -= 360f;
        return angle;
    }

    void ApplyInput()
    {
        // Apply steering
        bus.steerInput = smoothedSteer * sensitivity;

        // Apply throttle/brake if in gas/brake mode
        if (mode == GyroMode.TiltSteerWithGasBrake || mode == GyroMode.FullGyro)
        {
            // Only override if input handler isn't actively using touch pedals
            if (inputHandler == null || inputHandler.throttleSlider == null ||
                inputHandler.throttleSlider.value < 0.01f)
            {
                if (rawThrottle > 0.01f) bus.throttleInput = rawThrottle;
                if (rawBrake > 0.01f) bus.brakeInput = rawBrake;
            }
        }

        // In FullGyro mode, also use tilt for horn (tap phone)
        if (mode == GyroMode.FullGyro)
        {
            // Quick shake = horn
            if (Input.gyro != null && Input.gyro.enabled)
            {
                Vector3 gyroRot = Input.gyro.rotationRate;
                if (gyroRot.magnitude > 8f) // sharp movement
                {
                    BusHornSystem.Instance?.Honk();
                }
            }
        }
    }

    void UpdateTiltIndicator()
    {
        if (tiltIndicator == null) return;

        // Show tilt as a small dot moving in a circle
        float x = smoothedSteer * 50f; // 50px range
        float y = rawThrottle * 50f - rawBrake * 50f;
        tiltIndicator.anchoredPosition = new Vector2(x, y);
    }

    // ========== CALIBRATION ==========
    public void Calibrate()
    {
        // Record current orientation as "neutral" (level)
        Quaternion deviceRotation;

        if (gyroAvailable && Input.gyro.enabled)
        {
            deviceRotation = Input.gyro.attitude;
            deviceRotation = new Quaternion(deviceRotation.x, deviceRotation.y, -deviceRotation.z, -deviceRotation.w);
        }
        else
        {
            Vector3 accel = Input.acceleration;
            deviceRotation = Quaternion.LookRotation(-Vector3.forward, accel);
        }

        // We want this orientation to map to (0,0) steer, so offset = inverse
        calibrationOffset = Quaternion.Inverse(deviceRotation);
        isCalibrated = true;

        Debug.Log("Gyroscope calibrated");
        OnCalibrated?.Invoke();
        BusUIController.Instance?.ShowNotification("📱 Tilt calibrated! Hold phone naturally.");
    }

    public void Recalibrate()
    {
        isCalibrated = false;
        calibrationTimer = 0f;
        if (autoCalibrate)
            Invoke(nameof(Calibrate), 0.5f);
    }

    // ========== MODE CONTROL ==========
    public void SetMode(GyroMode newMode)
    {
        mode = newMode;
        if (newMode == GyroMode.Off)
        {
            // Reset inputs
            if (bus != null)
            {
                bus.steerInput = 0f;
                // Don't touch throttle/brake - user might be using touch
            }
        }
        else if (!gyroEnabled)
        {
            InitializeGyro();
        }

        OnGyroStatusChanged?.Invoke($"Gyro Mode: {newMode}");
    }

    public GyroMode GetMode() => mode;
    public bool IsGyroActive() => mode != GyroMode.Off && gyroEnabled;
    public float GetCurrentSteer() => smoothedSteer;
    public bool IsCalibrated() => isCalibrated;
}

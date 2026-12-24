using UnityEngine;

/// <summary>
/// INDIAN BUS SIMULATOR - Camera System
/// Driver POV, Chase Cam, Passenger View, Top Cam, Mirror Cam
/// Smooth follow with look-ahead and shake on bumps
/// </summary>
public class BusCameraRig : MonoBehaviour
{
    public static BusCameraRig Instance { get; private set; }

    public enum CameraMode { DriverPOV, Chase, PassengerFront, PassengerRear, TopDown, Mirror, FreeLook }

    [Header("=== CAMERA MODES ===")]
    public CameraMode currentMode = CameraMode.DriverPOV;
    public Camera mainCamera;

    [Header("=== REFERENCES ===")]
    public BusController bus;
    public Transform driverSeatPoint;    // Camera anchor at driver seat
    public Transform[] passengerPoints;  // Passenger seat camera anchors
    public Transform chasePoint;         // Behind bus
    public Transform topPoint;           // Above bus

    [Header("=== CHASE CAMERA SETTINGS ===")]
    public float chaseDistance = 12f;
    public float chaseHeight = 4.5f;
    public float chaseLookAhead = 6f;
    public float chaseSmoothSpeed = 5f;
    public float chaseFOV = 65f;

    [Header("=== DRIVER POV SETTINGS ===")]
    public float driverFOV = 70f;
    public float headBobAmount = 0.02f;
    public float headBobSpeed = 8f;

    [Header("=== SHAKE ON BUMPS ===")]
    public float shakeIntensity = 0.15f;
    public float shakeFrequency = 12f;

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private Vector3 velocity = Vector3.zero;
    private float shakeTimer = 0f;
    private int passengerIndex = 0;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Start()
    {
        if (bus == null) bus = FindObjectOfType<BusController>();
        ApplyCameraMode();
    }

    void LateUpdate()
    {
        if (bus == null || mainCamera == null) return;

        float speedFactor = Mathf.Clamp01(bus.speedKmh / 80f);

        switch (currentMode)
        {
            case CameraMode.DriverPOV:
                UpdateDriverPOV(speedFactor);
                break;
            case CameraMode.Chase:
                UpdateChase(speedFactor);
                break;
            case CameraMode.PassengerFront:
                UpdatePassenger(0, speedFactor);
                break;
            case CameraMode.PassengerRear:
                UpdatePassenger(passengerPoints != null && passengerPoints.Length > 1 ? 1 : 0, speedFactor);
                break;
            case CameraMode.TopDown:
                UpdateTopDown();
                break;
            case CameraMode.Mirror:
                UpdateMirror();
                break;
        }
    }

    void UpdateDriverPOV(float speedFactor)
    {
        if (driverSeatPoint == null) return;

        // Head bob on speed bumps / rough road
        Vector3 bob = Vector3.zero;
        if (bus.speedKmh > 5f)
        {
            bob = new Vector3(
                Mathf.Sin(Time.time * headBobSpeed) * headBobAmount * speedFactor,
                Mathf.Abs(Mathf.Sin(Time.time * headBobSpeed * 1.3f)) * headBobAmount * speedFactor,
                0f);
        }

        // Camera shake on acceleration/braking
        float accelShake = Mathf.Abs(bus.throttleInput - bus.brakeInput) * 0.01f;
        Vector3 shake = Random.insideUnitSphere * (shakeIntensity * accelShake);

        targetPosition = driverSeatPoint.position + bob + shake;
        targetRotation = driverSeatPoint.rotation;

        mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, targetPosition, 12f * Time.deltaTime);
        mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, targetRotation, 12f * Time.deltaTime);
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, driverFOV + speedFactor * 8f, Time.deltaTime * 3f);
    }

    void UpdateChase(float speedFactor)
    {
        Vector3 busPos = bus.transform.position;
        Vector3 busForward = bus.transform.forward;

        // Look ahead based on speed
        Vector3 lookTarget = busPos + busForward * (chaseLookAhead + speedFactor * 8f);

        // Chase position behind and above
        Vector3 desiredPos = busPos - busForward * chaseDistance + Vector3.up * chaseHeight;

        // Smooth follow
        mainCamera.transform.position = Vector3.SmoothDamp(
            mainCamera.transform.position, desiredPos, ref velocity, 1f / chaseSmoothSpeed);

        // Look at bus with look-ahead
        Quaternion targetRot = Quaternion.LookRotation(lookTarget - mainCamera.transform.position, Vector3.up);
        mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, targetRot, 5f * Time.deltaTime);

        // FOV widens with speed
        float targetFOV = chaseFOV + speedFactor * 15f;
        mainCamera.fieldOfView = Mathf.Lerp(mainCamera.fieldOfView, targetFOV, Time.deltaTime * 2f);
    }

    void UpdatePassenger(int index, float speedFactor)
    {
        if (passengerPoints == null || index >= passengerPoints.Length || passengerPoints[index] == null) return;

        Transform seat = passengerPoints[index];
        mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, seat.position, 8f * Time.deltaTime);
        mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, seat.rotation, 8f * Time.deltaTime);

        // Slight body sway
        float sway = Mathf.Sin(Time.time * 3f) * 0.5f * speedFactor;
        mainCamera.transform.Rotate(0, sway, 0);
    }

    void UpdateTopDown()
    {
        if (topPoint == null) return;
        Vector3 desired = bus.transform.position + Vector3.up * 50f;
        mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, desired, 4f * Time.deltaTime);
        mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, Quaternion.Euler(90f, bus.transform.eulerAngles.y, 0f), 4f * Time.deltaTime);
    }

    void UpdateMirror()
    {
        // Rear view mirror - positioned at rear of bus looking backward
        Vector3 mirrorPos = bus.transform.position - bus.transform.forward * 6f + Vector3.up * 3f;
        mainCamera.transform.position = mirrorPos;
        mainCamera.transform.rotation = Quaternion.LookRotation(-bus.transform.forward, Vector3.up);
    }

    public void CycleCamera()
    {
        currentMode = (CameraMode)(((int)currentMode + 1) % 7);
        ApplyCameraMode();
    }

    public void SetCamera(CameraMode mode)
    {
        currentMode = mode;
        ApplyCameraMode();
    }

    void ApplyCameraMode()
    {
        if (mainCamera == null) return;

        switch (currentMode)
        {
            case CameraMode.DriverPOV:
                mainCamera.fieldOfView = driverFOV;
                break;
            case CameraMode.Chase:
                mainCamera.fieldOfView = chaseFOV;
                break;
            case CameraMode.PassengerFront:
            case CameraMode.PassengerRear:
                mainCamera.fieldOfView = 75f;
                break;
            case CameraMode.TopDown:
                mainCamera.fieldOfView = 50f;
                break;
            case CameraMode.Mirror:
                mainCamera.fieldOfView = 60f;
                break;
        }
    }

    public CameraMode GetCurrentMode() => currentMode;
    public string GetModeName() => currentMode.ToString();
}

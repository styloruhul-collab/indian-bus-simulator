using UnityEngine;
using System.Collections;

/// <summary>
/// INDIAN BUS SIMULATOR - Core Bus Controller
/// Realistic physics for Indian city buses (Ashok Leyland / Tata style)
/// Left-hand drive, manual 6-speed gearbox, air brakes, suspension
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class BusController : MonoBehaviour
{
    [Header("=== BUS SPECIFICATIONS ===")]
    [Tooltip("Empty weight in kg (city bus ~8000, intercity ~12000)")]
    public float mass = 9500f;
    [Tooltip("Engine max torque in Nm (diesel ~450-700)")]
    public float maxTorque = 550f;
    [Tooltip("Engine max power in HP")]
    public float maxHP = 240f;
    [Tooltip("Top speed in km/h (city bus 80, intercity 100)")]
    public float topSpeedKmh = 85f;
    [Tooltip("Fuel consumption liters per 100km")]
    public float fuelConsumption = 28f;

    [Header("=== GEAR RATIOS (Ashok Leyland 6-Speed) ===")]
    public float[] gearRatios = { 0f, 6.2f, 3.6f, 2.2f, 1.5f, 1.1f, 0.85f, -5.5f }; // R=7th slot
    public float finalDriveRatio = 4.5f;
    public float wheelRadius = 0.55f;
    public int maxForwardGear = 6;
    public int reverseGearSlot = 7;

    [Header("=== BRAKE SYSTEM (Air Brakes) ===")]
    public float maxBrakeTorque = 12000f;
    public float handbrakeTorque = 8000f;
    public float serviceBrakeDecel = 8f; // m/s^2

    [Header("=== SUSPENSION & STEERING ===")]
    public float maxSteerAngle = 42f;
    public float steerSpeed = 8f;
    public float suspensionStrength = 3500f;
    public float suspensionDamping = 420f;
    public float wheelBase = 6.0f; // long wheelbase for bus
    public float frontTrack = 2.1f;
    public float rearTrack = 2.3f;
    [Tooltip("Bus sways in turns like a real heavy vehicle")]
    public float bodyRollFactor = 0.35f;

    [Header("=== WHEEL REFERENCES (assign in Inspector) ===")]
    public WheelCollider[] wheelColliders = new WheelCollider[6];
    public Transform[] wheelMeshes = new Transform[6];

    [Header("=== INPUT (set by BusInputHandler) ===")]
    [HideInInspector] public float throttleInput;      // 0..1
    [HideInInspector] public float brakeInput;         // 0..1
    [HideInInspector] public float steerInput;         // -1..1
    [HideInInspector] public bool handbrakeInput;
    [HideInInspector] public bool clutchPressed;
    [HideInInspector] public bool autoGear = true;     // Auto or Manual
    [HideInInspector] public int manualGear = 1;

    [Header("=== RUNTIME STATE ===")]
    public float speedKmh;
    public float engineRPM;
    public int currentGear = 1;
    public bool isEngineOn = true;
    public float fuelLevel = 100f;
    public bool reverseGear;

    // Events
    public System.Action<float> OnSpeedChanged;
    public System.Action<int> OnGearChanged;
    public System.Action<float> OnRPMChanged;
    public System.Action OnEngineStart;
    public System.Action OnEngineStop;
    public System.Action<float, int> OnOdometer; // km, trip

    private Rigidbody rb;
    private float currentSteer;
    private float engineInertia = 0.15f;
    private float currentRPM;
    private float rpmLerpSpeed = 8f;
    private bool engineRunning = true;
    private float odometerKm;
    private float tripKm;

    // Body roll
    private Transform busBody;
    private Quaternion busBodyStartRot;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = mass;
        rb.centerOfMass = new Vector3(0f, -0.4f, 0.2f); // low CoM for stability
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (transform.Find("Body") != null)
        {
            busBody = transform.Find("Body");
            busBodyStartRot = busBody.localRotation;
        }

        // Setup suspension
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            if (wheelColliders[i] == null) continue;
            var s = wheelColliders[i].suspensionDistance;
            wheelColliders[i].suspensionDistance = 0.35f;
            wheelColliders[i].spring = new JointSpring { spring = suspensionStrength, damper = suspensionDamping };
        }
    }

    void Start()
    {
        StartEngine();
    }

    void Update()
    {
        if (!isEngineOn) return;

        UpdateSpeed();
        UpdateEngineRPM();
        UpdateFuel();
        UpdateOdometer();

        // Animate wheels
        AnimateWheels();

        // Body roll on turns
        ApplyBodyRoll();

        // Auto gear shift
        if (autoGear && !clutchPressed) AutoShift();

        // Manual gear input
        if (!autoGear && !clutchPressed) ManualShift();

        OnSpeedChanged?.Invoke(speedKmh);
        OnRPMChanged?.Invoke(currentRPM);
    }

    void FixedUpdate()
    {
        if (!isEngineOn) { ApplyBrakes(1f); return; }

        float dt = Time.fixedDeltaTime;

        // Calculate engine torque based on gear
        float torque = 0f;
        float brakeTorque = 0f;

        float currentRatio = gearRatios[reverseGear ? reverseGearSlot : currentGear];
        float wheelTorque = maxTorque * throttleInput * (currentRatio * finalDriveRatio);

        // Engine braking when no throttle
        if (throttleInput < 0.01f)
        {
            wheelTorque = -maxTorque * 0.12f * (currentRatio * finalDriveRatio); // engine braking
        }

        // Apply brakes
        if (brakeInput > 0.01f)
        {
            brakeTorque = maxBrakeTorque * brakeInput;
        }
        if (handbrakeInput)
        {
            brakeTorque += handbrakeTorque;
        }

        // Apply to all wheels
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            if (wheelColliders[i] == null) continue;
            bool isDriveWheel = (i >= 2); // rear-wheel drive for buses
            if (isDriveWheel)
                wheelColliders[i].motorTorque = wheelTorque * 0.5f; // split between 4 rear wheels
            else
                wheelColliders[i].motorTorque = 0f;

            wheelColliders[i].brakeTorque = brakeTorque;
        }

        // Steering (front wheels only)
        currentSteer = Mathf.Lerp(currentSteer, steerInput * maxSteerAngle, steerSpeed * dt);
        wheelColliders[0].steerAngle = currentSteer;
        wheelColliders[1].steerAngle = currentSteer;

        // Anti-roll bar effect (simulate bus weight transfer)
        ApplyAntiRoll(0, 1);
        ApplyAntiRoll(2, 3);
        ApplyAntiRoll(4, 5);
    }

    void UpdateSpeed()
    {
        speedKmh = rb.linearVelocity.magnitude * 3.6f;
    }

    void UpdateEngineRPM()
    {
        // Estimate RPM from wheel speed and gear
        float wheelRPM = (speedKmh * 1000f) / (60f * 2f * Mathf.PI * wheelRadius);
        float currentRatio = gearRatios[reverseGear ? reverseGearSlot : currentGear] * finalDriveRatio;
        float targetRPM = currentRatio > 0.01f ? wheelRPM * currentRatio : 800f;

        // Idle RPM
        if (speedKmh < 1f && throttleInput < 0.01f)
            targetRPM = 750f; // idle

        // Rev up when accelerating
        targetRPM += throttleInput * 1200f;
        targetRPM = Mathf.Clamp(targetRPM, 600f, 2600f); // diesel engine range

        currentRPM = Mathf.Lerp(currentRPM, targetRPM, rpmLerpSpeed * Time.deltaTime);
        engineRPM = currentRPM;
    }

    void UpdateFuel()
    {
        if (fuelLevel <= 0f) return;
        float litersPerSec = (fuelConsumption / 100f) * (speedKmh / 3600f);
        fuelLevel -= litersPerSec * Time.deltaTime * 10f; // simplified
        fuelLevel = Mathf.Max(0f, fuelLevel);
        if (fuelLevel <= 0f) StopEngine();
    }

    void UpdateOdometer()
    {
        float km = speedKmh / 3600f * Time.deltaTime;
        odometerKm += km;
        tripKm += km;
        OnOdometer?.Invoke(odometerKm, (int)tripKm);
    }

    void AutoShift()
    {
        if (speedKmh < 1f && currentGear > 1 && throttleInput < 0.01f)
        {
            // Don't auto-shift while stopped unless braking
        }
        else if (currentRPM > 2200f && currentGear < maxForwardGear)
        {
            ShiftUp();
        }
        else if (currentRPM < 1200f && currentGear > 1)
        {
            ShiftDown();
        }

        // Reverse logic
        if (brakeInput > 0.5f && speedKmh < 1f && throttleInput > 0.01f && !reverseGear)
        {
            // Hold - wait for player to select reverse via gear lever
        }
    }

    void ManualShift()
    {
        // Gear changes handled by BusGearLever input
    }

    public void ShiftUp()
    {
        if (currentGear < maxForwardGear)
        {
            currentGear++;
            reverseGear = false;
            StartCoroutine(ClutchPause());
            OnGearChanged?.Invoke(currentGear);
        }
    }

    public void ShiftDown()
    {
        if (currentGear > 1)
        {
            currentGear--;
            reverseGear = false;
            StartCoroutine(ClutchPause());
            OnGearChanged?.Invoke(currentGear);
        }
    }

    public void SetGear(int gear)
    {
        if (gear == 0) // Neutral
        {
            currentGear = 0;
            reverseGear = false;
        }
        else if (gear < 0 || gear == reverseGearSlot) // Reverse
        {
            reverseGear = true;
        }
        else if (gear <= maxForwardGear)
        {
            currentGear = gear;
            reverseGear = false;
        }
        OnGearChanged?.Invoke(reverseGear ? -1 : currentGear);
        StartCoroutine(ClutchPause());
    }

    IEnumerator ClutchPause()
    {
        clutchPressed = true;
        yield return new WaitForSeconds(0.25f);
        clutchPressed = false;
    }

    void ApplyBrakes(float strength)
    {
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            if (wheelColliders[i] != null)
                wheelColliders[i].brakeTorque = maxBrakeTorque * strength;
        }
    }

    void ApplyAntiRoll(int leftIdx, int rightIdx)
    {
        if (wheelColliders[leftIdx] == null || wheelColliders[rightIdx] == null) return;
        float travelL = 1f;
        float travelR = 1f;

        bool groundedL = wheelColliders[leftIdx].GetGroundHit(out WheelHit hitL);
        if (groundedL) travelL = (-wheelColliders[leftIdx].transform.InverseTransformPoint(hitL.point).y - wheelColliders[leftIdx].suspensionDistance) / wheelColliders[leftIdx].suspensionDistance;

        bool groundedR = wheelColliders[rightIdx].GetGroundHit(out WheelHit hitR);
        if (groundedR) travelR = (-wheelColliders[rightIdx].transform.InverseTransformPoint(hitR.point).y - wheelColliders[rightIdx].suspensionDistance) / wheelColliders[rightIdx].suspensionDistance;

        float antiRollForce = (travelL - travelR) * suspensionStrength;

        if (groundedL) rb.AddForceAtPosition(wheelColliders[leftIdx].transform.up * -antiRollForce, wheelColliders[leftIdx].transform.position);
        if (groundedR) rb.AddForceAtPosition(wheelColliders[rightIdx].transform.up * antiRollForce, wheelColliders[rightIdx].transform.position);
    }

    void ApplyBodyRoll()
    {
        if (busBody == null) return;
        // Roll body opposite to steering for realism
        float targetRoll = -currentSteer * bodyRollFactor * (speedKmh / 60f);
        Quaternion target = busBodyStartRot * Quaternion.Euler(0f, 0f, Mathf.Clamp(targetRoll, -6f, 6f));
        busBody.localRotation = Quaternion.Slerp(busBody.localRotation, target, Time.deltaTime * 3f);
    }

    void AnimateWheels()
    {
        for (int i = 0; i < wheelColliders.Length; i++)
        {
            if (wheelColliders[i] == null || wheelMeshes[i] == null) continue;
            wheelColliders[i].GetWorldPose(out Vector3 pos, out Quaternion rot);
            wheelMeshes[i].SetPositionAndRotation(pos, rot);
        }
    }

    public void StartEngine()
    {
        if (isEngineOn) return;
        isEngineOn = true;
        engineRunning = true;
        OnEngineStart?.Invoke();
    }

    public void StopEngine()
    {
        isEngineOn = false;
        engineRunning = false;
        throttleInput = 0f;
        brakeInput = 1f;
        OnEngineStop?.Invoke();
    }

    public float GetSpeedNormalized() => speedKmh / topSpeedKmh;
    public float GetRPMNormalized() => currentRPM / 2600f;
    public int GetCurrentGearDisplay() => reverseGear ? -1 : currentGear;
    public float GetFuelPercent() => fuelLevel;
}

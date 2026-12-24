using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// INDIAN BUS SIMULATOR - HUD UI Controller
/// Speedometer, gear indicator, fuel, RPM, passenger count, minimap, fare
/// </summary>
public class BusUIController : MonoBehaviour
{
    public static BusUIController Instance { get; private set; }

    [Header("=== BUS & SYSTEMS ===")]
    public BusController bus;
    public BusDoorController doors;
    public BusHornSystem horn;
    public BusLightSystem lights;

    [Header("=== SPEED & GEAR ===")]
    public TextMeshProUGUI speedText;         // "65 km/h"
    public TextMeshProUGUI gearText;          // "D3" or "R"
    public TextMeshProUGUI rpmText;           // "1800 RPM"
    public Image speedBar;                    // 0..1 fill
    public Image rpmBar;                      // 0..1 fill
    public RectTransform speedNeedle;        // for analog speedometer

    [Header("=== FUEL & ENGINE ===")]
    public Image fuelBar;
    public TextMeshProUGUI fuelText;         // "78%"
    public TextMeshProUGUI engineStatus;     // "ON" / "OFF"
    public GameObject engineWarningLight;    // red oil light
    public GameObject fuelWarningLight;

    [Header("=== PASSENGER & FARE ===")]
    public TextMeshProUGUI passengerCountText; // "12/40"
    public TextMeshProUGUI fareText;           // "₹45"
    public TextMeshProUGUI tripText;           // "Trip: 5.2 km"
    public TextMeshProUGUI destinationText;    // "Next: Howrah Bridge"
    public TextMeshProUGUI timeText;           // "10:30 AM"
    public Image passengerLoadBar;

    [Header("=== INDICATOR ICONS ===")]
    public GameObject leftIndicatorIcon;
    public GameObject rightIndicatorIcon;
    public GameObject hazardIcon;
    public GameObject headlightIcon;
    public GameObject brakeIcon;
    public GameObject reverseIcon;
    public GameObject doorOpenIcon;
    public GameObject seatbeltIcon;

    [Header("=== MINIMAP ===")]
    public RawImage minimapImage;       // RenderTexture from top camera
    public RectTransform minimapPlayerIcon;
    public RectTransform minimapRouteLine;

    [Header("=== NOTIFICATION ===")]
    public TextMeshProUGUI notificationText;
    public float notificationDuration = 3f;

    [Header("=== GPS / NAVIGATION ===")]
    public RectTransform gpsArrow;
    public TextMeshProUGUI gpsDistanceText; // "500m"

    private float notificationTimer = 0f;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (bus == null) bus = FindObjectOfType<BusController>();
        if (doors == null) doors = FindObjectOfType<BusDoorController>();

        // Subscribe to events
        if (bus != null)
        {
            bus.OnGearChanged += OnGearChanged;
            bus.OnEngineStart += () => ShowNotification("Engine Started");
            bus.OnEngineStop += () => ShowNotification("Engine Stopped");
        }

        if (doors != null)
        {
            doors.OnDoorsOpened += () => ShowNotification("Doors Open - Passengers Boarding");
            doors.OnDoorsClosed += () => ShowNotification("Doors Closed");
            doors.OnPassengerBoarded += (count) => ShowNotification($"Passenger Boarded ({count})");
        }

        UpdateTime();
        InvokeRepeating(nameof(UpdateTime), 1f, 1f);
    }

    void Update()
    {
        if (bus == null) return;

        UpdateSpeedometer();
        UpdateGearIndicator();
        UpdateFuel();
        UpdateEngineStatus();
        UpdatePassengerInfo();
        UpdateIndicatorIcons();
        UpdateMinimap();

        // Notification fade
        if (notificationTimer > 0f)
        {
            notificationTimer -= Time.deltaTime;
            if (notificationTimer <= 0f && notificationText != null)
                notificationText.text = "";
        }
    }

    void UpdateSpeedometer()
    {
        float speed = bus.speedKmh;

        if (speedText != null)
            speedText.text = $"{Mathf.RoundToInt(speed)} km/h";

        if (speedBar != null)
            speedBar.fillAmount = Mathf.Clamp01(speed / bus.topSpeedKmh);

        // Analog needle: 0..270 degrees
        if (speedNeedle != null)
        {
            float needleAngle = Mathf.Lerp(-135f, 135f, Mathf.Clamp01(speed / bus.topSpeedKmh));
            speedNeedle.localRotation = Quaternion.Euler(0, 0, -needleAngle);
        }

        // RPM bar
        if (rpmBar != null)
            rpmBar.fillAmount = bus.GetRPMNormalized();

        if (rpmText != null)
            rpmText.text = $"{Mathf.RoundToInt(bus.engineRPM)} RPM";
    }

    void UpdateGearIndicator()
    {
        if (gearText == null) return;

        int gear = bus.GetCurrentGearDisplay();
        if (gear == -1)
            gearText.text = "R";  // Reverse
        else if (gear == 0)
            gearText.text = "N";  // Neutral
        else
            gearText.text = $"D{gear}"; // Drive gear
    }

    void UpdateFuel()
    {
        float fuel = bus.GetFuelPercent();
        if (fuelBar != null) fuelBar.fillAmount = fuel / 100f;
        if (fuelText != null) fuelText.text = $"{Mathf.RoundToInt(fuel)}%";

        if (fuelWarningLight != null)
            fuelWarningLight.SetActive(fuel < 15f);
    }

    void UpdateEngineStatus()
    {
        if (engineStatus != null)
            engineStatus.text = bus.isEngineOn ? "ON" : "OFF";
        if (engineWarningLight != null)
            engineWarningLight.SetActive(!bus.isEngineOn);
    }

    void UpdatePassengerInfo()
    {
        if (doors == null) return;

        if (passengerCountText != null)
            passengerCountText.text = $"{doors.GetPassengerCount()}/{doors.GetMaxCapacity()}";

        if (passengerLoadBar != null)
            passengerLoadBar.fillAmount = doors.GetLoadPercent();

        if (doorOpenIcon != null)
            doorOpenIcon.SetActive(doors.AreDoorsOpen());
    }

    void UpdateIndicatorIcons()
    {
        if (lights == null) return;

        if (leftIndicatorIcon != null) leftIndicatorIcon.SetActive(lights.leftIndicatorOn);
        if (rightIndicatorIcon != null) rightIndicatorIcon.SetActive(lights.rightIndicatorOn);
        if (hazardIcon != null) hazardIcon.SetActive(lights.hazardsOn);
        if (headlightIcon != null) headlightIcon.SetActive(lights.headlightsOn);
        if (brakeIcon != null) brakeIcon.SetActive(bus.brakeInput > 0.05f);
        if (reverseIcon != null) reverseIcon.SetActive(bus.reverseGear);
    }

    void UpdateMinimap()
    {
        if (minimapPlayerIcon == null || bus == null) return;

        // Rotate player icon with bus heading
        float angle = bus.transform.eulerAngles.y;
        minimapPlayerIcon.localRotation = Quaternion.Euler(0, 0, -angle);
    }

    void UpdateTime()
    {
        if (timeText != null)
            timeText.text = System.DateTime.Now.ToString("hh:mm tt");
    }

    void OnGearChanged(int gear)
    {
        // Gear change notification for manual mode
        if (!bus.autoGear)
        {
            string gearName = gear == -1 ? "REVERSE" : gear == 0 ? "NEUTRAL" : $"GEAR {gear}";
            ShowNotification(gearName);
        }
    }

    public void ShowNotification(string message)
    {
        if (notificationText == null) return;
        notificationText.text = message;
        notificationTimer = notificationDuration;
    }

    public void SetFare(float amount)
    {
        if (fareText != null)
            fareText.text = $"₹{Mathf.RoundToInt(amount)}";
    }

    public void SetDestination(string name)
    {
        if (destinationText != null)
            destinationText.text = $"Next: {name}";
    }

    public void SetGPSDistance(float meters)
    {
        if (gpsDistanceText != null)
        {
            if (meters >= 1000f)
                gpsDistanceText.text = $"{meters / 1000f:F1} km";
            else
                gpsDistanceText.text = $"{Mathf.RoundToInt(meters)} m";
        }
    }

    public void SetGPSTurnAngle(float angle)
    {
        if (gpsArrow != null)
            gpsArrow.localRotation = Quaternion.Euler(0, 0, -angle);
    }
}

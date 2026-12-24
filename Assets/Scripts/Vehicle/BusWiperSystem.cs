using UnityEngine;

/// <summary>
/// INDIAN BUS SIMULATOR - Wiper System
/// Windshield wipers for rain, with different speed modes
/// </summary>
public class BusWiperSystem : MonoBehaviour
{
    public static BusWiperSystem Instance { get; private set; }

    public enum WiperMode { Off, Low, High, Intermittent }

    [Header("=== WIPER REFERENCES ===")]
    public Transform leftWiperPivot;
    public Transform rightWiperPivot;
    public float wiperSpeedLow = 1.2f;
    public float wiperSpeedHigh = 2.5f;
    public float wiperAngle = 45f;

    [Header("=== SETTINGS ===")]
    public WiperMode currentMode = WiperMode.Off;

    private float wiperTimer = 0f;
    private float wiperPhase = 0f; // 0..1 for oscillation

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Update()
    {
        if (currentMode == WiperMode.Off)
        {
            // Return wipers to rest position
            SetWiperRotation(0f);
            return;
        }

        float speed = currentMode == WiperMode.High ? wiperSpeedHigh : wiperSpeedLow;

        if (currentMode == WiperMode.Intermittent)
        {
            wiperTimer += Time.deltaTime;
            if (wiperTimer > 2f) // one wipe every 2 seconds
            {
                wiperPhase += Time.deltaTime * speed;
                if (wiperPhase > 2f) { wiperPhase = 0f; wiperTimer = 0f; }
            }
        }
        else
        {
            wiperPhase += Time.deltaTime * speed;
            if (wiperPhase > 2f) wiperPhase -= 2f; // loop
        }

        // Oscillate: 0 -> 1 -> 0
        float t = wiperPhase <= 1f ? wiperPhase : 2f - wiperPhase;
        float angle = t * wiperAngle;
        SetWiperRotation(angle);
    }

    void SetWiperRotation(float angle)
    {
        if (leftWiperPivot != null)
            leftWiperPivot.localRotation = Quaternion.Euler(0, 0, angle);
        if (rightWiperPivot != null)
            rightWiperPivot.localRotation = Quaternion.Euler(0, 0, -angle);
    }

    public void ToggleWipers()
    {
        switch (currentMode)
        {
            case WiperMode.Off: currentMode = WiperMode.Low; break;
            case WiperMode.Low: currentMode = WiperMode.High; break;
            case WiperMode.High: currentMode = WiperMode.Intermittent; break;
            case WiperMode.Intermittent: currentMode = WiperMode.Off; break;
        }
    }

    public void SetMode(WiperMode mode) => currentMode = mode;
    public WiperMode GetMode() => currentMode;
    public string GetModeName() => currentMode.ToString();
}

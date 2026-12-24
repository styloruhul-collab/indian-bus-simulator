using UnityEngine;
using System.Collections;

/// <summary>
/// INDIAN BUS SIMULATOR - Light System
/// Headlights, indicators (left/right), hazard lights, brake lights, reverse lights
/// </summary>
public class BusLightSystem : MonoBehaviour
{
    public static BusLightSystem Instance { get; private set; }

    [Header("=== LIGHT REFERENCES ===")]
    public Light[] headlights;         // Front main lights
    public Light[] indicatorsLeft;     // Left turn signal
    public Light[] indicatorsRight;    // Right turn signal
    public Light[] hazardLights;       // All 4 indicators
    public Light[] brakeLights;        // Rear red
    public Light[] reverseLights;      // Rear white
    public Light[] dashboardLight;     // Interior dashboard glow
    public Light[] cabinLights;        // Passenger cabin lights

    [Header("=== SETTINGS ===")]
    public float headlightIntensity = 2.5f;
    public float indicatorBlinkSpeed = 1.5f; // blinks per second

    [Header("=== STATE ===")]
    public bool headlightsOn = false;
    public bool hazardsOn = false;
    public bool leftIndicatorOn = false;
    public bool rightIndicatorOn = false;

    private float blinkTimer = 0f;
    private bool blinkState = false;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        ApplyLightStates();
    }

    void Update()
    {
        // Indicator blinking logic
        if (leftIndicatorOn || rightIndicatorOn || hazardsOn)
        {
            blinkTimer += Time.deltaTime * indicatorBlinkSpeed;
            if (blinkTimer >= 1f)
            {
                blinkTimer = 0f;
                blinkState = !blinkState;
                ApplyLightStates();
            }
        }
    }

    public void ToggleHeadlights()
    {
        headlightsOn = !headlightsOn;
        ApplyLightStates();
    }

    public void IndicatorLeft()
    {
        if (leftIndicatorOn) { leftIndicatorOn = false; }
        else { leftIndicatorOn = true; rightIndicatorOn = false; hazardsOn = false; }
        blinkTimer = 0f; blinkState = true;
        ApplyLightStates();
    }

    public void IndicatorRight()
    {
        if (rightIndicatorOn) { rightIndicatorOn = false; }
        else { rightIndicatorOn = true; leftIndicatorOn = false; hazardsOn = false; }
        blinkTimer = 0f; blinkState = true;
        ApplyLightStates();
    }

    public void ToggleHazards()
    {
        hazardsOn = !hazardsOn;
        leftIndicatorOn = false;
        rightIndicatorOn = false;
        blinkTimer = 0f; blinkState = true;
        ApplyLightStates();
    }

    public void SetBrakeLights(bool on)
    {
        SetLights(brakeLights, on);
    }

    public void SetReverseLights(bool on)
    {
        SetLights(reverseLights, on);
    }

    void ApplyLightStates()
    {
        // Headlights
        SetLights(headlights, headlightsOn);

        // Dashboard light always on when engine running
        SetLights(dashboardLight, true);

        // Indicators
        bool leftBlink = leftIndicatorOn && blinkState;
        bool rightBlink = rightIndicatorOn && blinkState;
        bool hazardBlink = hazardsOn && blinkState;

        SetLights(indicatorsLeft, leftBlink || hazardBlink);
        SetLights(indicatorsRight, rightBlink || hazardBlink);

        if (hazardsOn) SetLights(hazardLights, blinkState);
        else SetLights(hazardLights, false);
    }

    void SetLights(Light[] lights, bool on)
    {
        if (lights == null) return;
        foreach (Light l in lights)
        {
            if (l == null) continue;
            l.enabled = on;
            if (on && l.type == LightType.Spot)
                l.intensity = headlightIntensity;
        }
    }

    /// <summary>Called by BusController when braking</summary>
    public void OnBrakeInput(float brakeAmount)
    {
        SetBrakeLights(brakeAmount > 0.05f);
    }

    /// <summary>Called when reversing</summary>
    public void OnReverseGear(bool reverse)
    {
        SetReverseLights(reverse);
    }
}

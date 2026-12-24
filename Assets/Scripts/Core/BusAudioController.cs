using UnityEngine;

/// <summary>
/// INDIAN BUS SIMULATOR - Audio System
/// Realistic diesel engine sound, air brakes, door, ambient city sounds
/// </summary>
public class BusAudioController : MonoBehaviour
{
    public static BusAudioController Instance { get; private set; }

    [Header("=== BUS REFERENCE ===")]
    public BusController bus;

    [Header("=== ENGINE SOUND ===")]
    public AudioSource engineSource;
    public AudioClip engineIdleClip;
    public AudioClip engineRunningClip; // loop
    public AudioClip engineStartClip;
    public AudioClip engineStopClip;

    [Header("=== BRAKE & AIR ===")]
    public AudioSource brakeSource;
    public AudioClip airBrakeHiss;
    public AudioClip serviceBrakeSqueal;
    public AudioClip handbrakeAir;

    [Header("=== DOOR & MISC ===")]
    public AudioSource doorSource;
    public AudioClip doorOpen;
    public AudioClip doorClose;
    public AudioClip ticketMachine;
    public AudioClip conductorBell;
    public AudioClip wiperSound;

    [Header("=== AMBIENT CITY ===")]
    public AudioSource ambientSource;
    public AudioClip[] cityAmbience; // horns, vendors, traffic
    public AudioClip rainAmbience;
    public AudioClip nightAmbience;

    [Header("=== SETTINGS ===")]
    public float enginePitchMin = 0.6f;
    public float enginePitchMax = 1.8f;
    public float engineVolume = 0.7f;

    private bool wasBraking = false;
    private bool wasEngineOn = true;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (bus == null) bus = FindObjectOfType<BusController>();

        // Setup audio sources
        if (engineSource == null) engineSource = gameObject.AddComponent<AudioSource>();
        if (brakeSource == null) brakeSource = gameObject.AddComponent<AudioSource>();
        if (doorSource == null) doorSource = gameObject.AddComponent<AudioSource>();
        if (ambientSource == null) ambientSource = gameObject.AddComponent<AudioSource>();

        engineSource.loop = true;
        engineSource.playOnAwake = false;
        engineSource.spatialBlend = 0.4f;
        engineSource.maxDistance = 50f;

        ambientSource.loop = true;
        ambientSource.playOnAwake = false;
        ambientSource.volume = 0.3f;

        // Subscribe to bus events
        if (bus != null)
        {
            bus.OnEngineStart += PlayEngineStart;
            bus.OnEngineStop += PlayEngineStop;
        }

        // Start idle engine sound
        if (engineRunningClip != null)
        {
            engineSource.clip = engineRunningClip;
            engineSource.Play();
        }
    }

    void Update()
    {
        if (bus == null) return;

        // Engine pitch based on RPM
        float rpmNorm = bus.GetRPMNormalized();
        if (engineSource != null && engineSource.isPlaying)
        {
            engineSource.pitch = Mathf.Lerp(enginePitchMin, enginePitchMax, rpmNorm);
            engineSource.volume = engineVolume * (bus.isEngineOn ? 1f : 0.3f);
        }

        // Air brake hiss when braking
        bool isBraking = bus.brakeInput > 0.3f;
        if (isBraking && !wasBraking && airBrakeHiss != null)
        {
            brakeSource.PlayOneShot(airBrakeHiss, 0.6f);
        }
        wasBraking = isBraking;

        // Reverse beep
        if (bus.reverseGear && !bus.isEngineOn == false)
        {
            // Optional: reverse warning beep
        }
    }

    public void PlayEngineStart()
    {
        if (engineStartClip != null)
            doorSource.PlayOneShot(engineStartClip); // use any source
        if (engineRunningClip != null)
        {
            engineSource.clip = engineRunningClip;
            engineSource.Play();
        }
    }

    public void PlayEngineStop()
    {
        if (engineStopClip != null)
            doorSource.PlayOneShot(engineStopClip);
        engineSource.Stop();
    }

    public void PlayDoorOpen() { if (doorOpen) doorSource.PlayOneShot(doorOpen, 0.8f); }
    public void PlayDoorClose() { if (doorClose) doorSource.PlayOneShot(doorClose, 0.8f); }
    public void PlayTicket() { if (ticketMachine) doorSource.PlayOneShot(ticketMachine, 0.7f); }
    public void PlayConductorBell() { if (conductorBell) doorSource.PlayOneShot(conductorBell, 0.8f); }

    public void SetAmbient(AudioClip clip)
    {
        if (ambientSource != null && clip != null)
        {
            ambientSource.clip = clip;
            ambientSource.Play();
        }
    }

    public void PlayRainAmbience() => SetAmbient(rainAmbience);
    public void PlayNightAmbience() => SetAmbient(nightAmbience);
    public void PlayCityAmbience()
    {
        if (cityAmbience != null && cityAmbience.Length > 0)
            SetAmbient(cityAmbience[Random.Range(0, cityAmbience.Length)]);
    }
}

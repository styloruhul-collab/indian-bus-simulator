using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Musical Horn System
/// Real Indian buses play songs on their horns! This system generates
/// musical horn melodies procedurally (or with audio clips).
/// </summary>
public class BusHornSystem : MonoBehaviour
{
    public static BusHornSystem Instance { get; private set; }

    [Header("=== HORN SETTINGS ===")]
    [Tooltip("Horn volume 0-1")]
    [Range(0f, 1f)] public float hornVolume = 0.9f;
    [Tooltip("Use procedural tone (no audio clips needed) or audio clips")]
    public bool useProceduralTone = true;
    public AudioClip[] hornClips; // Assign Indian horn melodies here

    [Header("=== PROCEDURAL HORN TONES ===")]
    public float baseFrequency = 440f; // A4
    public float hornSweepSpeed = 0.15f;

    // Indian horn melody presets (frequencies in Hz, duration in seconds)
    public enum HornMelody
    {
        Standard,      // Beep beep - normal
        BombayStyle,   // Long wailing horn - Mumbai BEST
        DelhiDTC,      // Two-tone beep
        Karnataka,     // Musical tune - Karnataka state buses
        KeralaGreen,   // Soft melodic horn
        TamilNadu,     // Aggressive rapid beeps
        BengalYellow,  // Gentle double tone - Kolkata
        Punjab,        // Loud long horn
        Bollywood,     // Famous "pom-pom-pa" tune
        TempleBell,    // Ding dong - like temple
        Custom
    }

    public HornMelody currentMelody = HornMelody.BombayStyle;
    public bool isHonking = false;

    // Procedural audio
    private AudioSource audioSource;
    private Coroutine hornRoutine;

    // Melody note data: [frequency multiplier, duration]
    private Dictionary<HornMelody, float[][]> melodies = new Dictionary<HornMelody, float[][]>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0.7f; // 3D sound
        audioSource.rolloffMode = AudioRolloffMode.Linear;
        audioSource.maxDistance = 80f;

        BuildMelodyDatabase();
    }

    void BuildMelodyDatabase()
    {
        // Each melody: array of {frequencyMultiplier, durationSeconds, gapAfter}
        melodies[HornMelody.Standard] = new float[][] {
            new float[] { 1f, 0.15f, 0.05f },
            new float[] { 1f, 0.15f, 0f }
        };

        melodies[HornMelody.BombayStyle] = new float[][] {
            new float[] { 1f, 0.8f, 0.1f },   // long wail
            new float[] { 1.2f, 0.3f, 0.05f },
            new float[] { 1f, 0.2f, 0f }
        };

        melodies[HornMelody.DelhiDTC] = new float[][] {
            new float[] { 0.9f, 0.12f, 0.08f },
            new float[] { 1.1f, 0.12f, 0.1f },
            new float[] { 0.9f, 0.12f, 0.08f },
            new float[] { 1.1f, 0.12f, 0f }
        };

        melodies[HornMelody.Karnataka] = new float[][] {
            new float[] { 1f, 0.15f, 0.05f },
            new float[] { 1.25f, 0.15f, 0.05f },
            new float[] { 1.5f, 0.15f, 0.05f },
            new float[] { 1.25f, 0.15f, 0.05f },
            new float[] { 1f, 0.3f, 0f }
        };

        melodies[HornMelody.KeralaGreen] = new float[][] {
            new float[] { 1f, 0.2f, 0.1f },
            new float[] { 1.19f, 0.2f, 0.1f }, // minor third
            new float[] { 1.33f, 0.35f, 0f }
        };

        melodies[HornMelody.TamilNadu] = new float[][] {
            new float[] { 1.2f, 0.08f, 0.03f },
            new float[] { 1.2f, 0.08f, 0.03f },
            new float[] { 1.2f, 0.08f, 0.03f },
            new float[] { 1.2f, 0.08f, 0.03f },
            new float[] { 1.2f, 0.08f, 0.03f },
            new float[] { 1.2f, 0.2f, 0f }
        };

        melodies[HornMelody.BengalYellow] = new float[][] {
            new float[] { 1f, 0.18f, 0.12f },
            new float[] { 1f, 0.18f, 0f }
        };

        melodies[HornMelody.Punjab] = new float[][] {
            new float[] { 1f, 1.2f, 0f } // one long blast
        };

        melodies[HornMelody.Bollywood] = new float[][] { // "pom-pom-pa"
            new float[] { 1f, 0.15f, 0.08f },
            new float[] { 1f, 0.15f, 0.08f },
            new float[] { 1.5f, 0.35f, 0f }
        };

        melodies[HornMelody.TempleBell] = new float[][] {
            new float[] { 1f, 0.4f, 0.2f },
            new float[] { 0.75f, 0.5f, 0f }
        };
    }

    /// <summary>Play the current horn melody</summary>
    public void Honk()
    {
        if (isHonking) return; // don't stack
        if (hornRoutine != null) StopCoroutine(hornRoutine);
        hornRoutine = StartCoroutine(PlayMelody());
    }

    /// <summary>Play a specific melody (for setting horn tune in garage)</summary>
    public void Honk(HornMelody melody)
    {
        currentMelody = melody;
        Honk();
    }

    /// <summary>Long press horn (hold button)</summary>
    public void HonkHold()
    {
        if (isHonking) return;
        if (hornRoutine != null) StopCoroutine(hornRoutine);
        hornRoutine = StartCoroutine(PlayMelodyHold());
    }

    public void StopHorn()
    {
        if (hornRoutine != null) StopCoroutine(hornRoutine);
        isHonking = false;
        if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
    }

    IEnumerator PlayMelody()
    {
        isHonking = true;

        if (!useProceduralTone && hornClips.Length > 0)
        {
            // Use pre-recorded horn audio clip
            int idx = Mathf.Clamp((int)currentMelody, 0, hornClips.Length - 1);
            audioSource.PlayOneShot(hornClips[idx], hornVolume);
            yield return new WaitForSeconds(hornClips[idx].length);
            isHonking = false;
            yield break;
        }

        // Procedural horn generation
        float[][] melody = melodies[currentMelody];
        foreach (float[] note in melody)
        {
            float freqMultiplier = note[0];
            float duration = note[1];
            float gap = note[2];

            yield return StartCoroutine(PlayTone(baseFrequency * freqMultiplier, duration));
            if (gap > 0f) yield return new WaitForSeconds(gap);
        }

        isHonking = false;
    }

    IEnumerator PlayMelodyHold()
    {
        // Continuous horn while held (for long press)
        isHonking = true;
        float[][] melody = melodies[currentMelody];
        while (isHonking)
        {
            foreach (float[] note in melody)
            {
                if (!isHonking) break;
                yield return StartCoroutine(PlayTone(baseFrequency * note[0], note[1]));
            }
        }
    }

    IEnumerator PlayTone(float frequency, float duration)
    {
        // Generate horn sound using AudioClip
        int sampleRate = 44100;
        int sampleCount = (int)(sampleRate * duration);
        AudioClip clip = AudioClip.Create("Horn", sampleCount, 1, sampleRate, false);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            // Dual-tone horn (real horns have two frequencies)
            float sample = Mathf.Sin(2f * Mathf.PI * frequency * t) * 0.5f
                         + Mathf.Sin(2f * Mathf.PI * frequency * 1.5f * t) * 0.3f;
            // Slight vibrato for realism
            sample += Mathf.Sin(2f * Mathf.PI * frequency * 2f * t) * 0.1f
                    * Mathf.Sin(2f * Mathf.PI * 6f * t);
            // Fade in/out to avoid clicks
            float fade = 1f;
            if (t < 0.02f) fade = t / 0.02f;
            if (t > duration - 0.02f) fade = (duration - t) / 0.02f;
            samples[i] = sample * fade * hornVolume * 0.3f;
        }

        clip.SetData(samples, 0);
        audioSource.PlayOneShot(clip);
        yield return new WaitForSeconds(duration);
    }

    /// <summary>Set horn tune from garage/customization</summary>
    public void SetMelody(HornMelody melody) => currentMelody = melody;
    public string GetMelodyName() => currentMelody.ToString();
}

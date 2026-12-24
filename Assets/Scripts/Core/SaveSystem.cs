using UnityEngine;
using System.IO;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// INDIAN BUS SIMULATOR - Save System
/// Encrypted local save + optional cloud save (Firebase/PlayFab)
/// </summary>
public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    [System.Serializable]
    public class SaveData
    {
        // Profile
        public string playerName;
        public int level;
        public int experience;
        public float wallet;
        public int rank;

        // Progress
        public int totalTrips;
        public float totalDistance;
        public int totalPassengers;
        public float totalEarnings;
        public float totalFines;

        // Unlocks
        public string[] unlockedBuses;
        public string[] unlockedCities;
        public string currentBus;
        public string currentCity;

        // Settings
        public int qualityLevel;
        public int controlScheme;
        public float volume;
        public float sensitivity;
        public bool gyroEnabled;
        public int hornIndex;

        // Stats
        public int redLightViolations;
        public int crashes;
        public float playTimeSeconds;

        // Metadata
        public string lastSaved;
        public int saveVersion = 1;
    }

    [Header("=== SETTINGS ===")]
    public bool encryptSave = true;
    public bool autoSave = true;
    public float autoSaveInterval = 60f; // seconds
    public bool useCloudSave = false; // Enable when Firebase is set up

    private string savePath;
    private string fileName = "bus_sim_save.dat";
    private float autoSaveTimer;

    // Encryption key (in production, use KeyStore/Keystore on Android)
    private string encryptionKey = "IndianBusSim2026";

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        savePath = Path.Combine(Application.persistentDataPath, fileName);
        Debug.Log($"Save path: {savePath}");
    }

    void Update()
    {
        if (!autoSave) return;

        autoSaveTimer += Time.deltaTime;
        if (autoSaveTimer >= autoSaveInterval)
        {
            autoSaveTimer = 0f;
            Save();
        }
    }

    // ========== SAVE ==========
    public void Save()
    {
        if (CareerSystem.Instance == null) return;

        SaveData data = CollectSaveData();

        string json = JsonUtility.ToJson(data, true);

        if (encryptSave)
            json = Encrypt(json);

        File.WriteAllText(savePath, json);
        Debug.Log("Game saved successfully!");

        // Cloud save (optional)
        if (useCloudSave)
            SaveToCloud(data);
    }

    SaveData CollectSaveData()
    {
        var profile = CareerSystem.Instance.profile;

        return new SaveData
        {
            playerName = profile.playerName,
            level = profile.level,
            experience = profile.experience,
            wallet = profile.wallet,
            rank = (int)profile.rank,

            totalTrips = profile.totalTripsCompleted,
            totalDistance = profile.totalDistanceKm,
            totalPassengers = profile.totalPassengersCarried,
            totalEarnings = profile.totalEarned,
            totalFines = profile.totalFines,

            unlockedBuses = profile.unlockedBuses.ToArray(),
            unlockedCities = profile.unlockedCities.ToArray(),
            currentBus = profile.currentBusId,
            currentCity = profile.currentCity,

            qualityLevel = QualitySettings.GetQualityLevel(),
            controlScheme = 0, // read from settings
            volume = AudioListener.volume,
            sensitivity = 1f,
            gyroEnabled = GyroControl.Instance != null && GyroControl.Instance.IsGyroActive(),
            hornIndex = BusHornSystem.Instance != null ? (int)BusHornSystem.Instance.currentMelody : 0,

            redLightViolations = profile.totalRedLightsViolated,
            crashes = profile.totalCrashes,
            playTimeSeconds = Time.realtimeSinceStartup,

            lastSaved = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };
    }

    // ========== LOAD ==========
    public bool Load()
    {
        if (!File.Exists(savePath))
        {
            Debug.Log("No save file found - starting new game");
            return false;
        }

        try
        {
            string content = File.ReadAllText(savePath);

            if (encryptSave)
                content = Decrypt(content);

            SaveData data = JsonUtility.FromJson<SaveData>(content);

            if (data == null)
            {
                Debug.LogError("Failed to parse save data");
                return false;
            }

            ApplySaveData(data);
            Debug.Log($"Game loaded: Level {data.level}, ₹{data.wallet}");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load save: {e.Message}");
            return false;
        }
    }

    void ApplySaveData(SaveData data)
    {
        if (CareerSystem.Instance == null) return;

        var profile = CareerSystem.Instance.profile;
        profile.playerName = data.playerName;
        profile.level = data.level;
        profile.experience = data.experience;
        profile.wallet = data.wallet;
        profile.rank = (DriverRank)data.rank;

        profile.totalTripsCompleted = data.totalTrips;
        profile.totalDistanceKm = data.totalDistance;
        profile.totalPassengersCarried = data.totalPassengers;
        profile.totalEarned = data.totalEarnings;
        profile.totalFines = data.totalFines;

        profile.unlockedBuses.Clear();
        profile.unlockedBuses.AddRange(data.unlockedBuses);
        profile.unlockedCities.Clear();
        profile.unlockedCities.AddRange(data.unlockedCities);
        profile.currentBusId = data.currentBus;
        profile.currentCity = data.currentCity;

        // Settings
        QualitySettings.SetQualityLevel(data.qualityLevel);
        AudioListener.volume = data.volume;

        if (GyroControl.Instance != null)
        {
            GyroControl.Instance.SetMode(data.gyroEnabled ?
                GyroControl.GyroMode.TiltSteerWithGasBrake :
                GyroControl.GyroMode.Off);
        }

        if (BusHornSystem.Instance != null)
            BusHornSystem.Instance.SetMelody((BusHornSystem.HornMelody)data.hornIndex);
    }

    // ========== DELETE ==========
    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted");
        }
    }

    public bool HasSave()
    {
        return File.Exists(savePath);
    }

    // ========== ENCRYPTION ==========
    string Encrypt(string plainText)
    {
        byte[] key = Encoding.UTF8.GetBytes(encryptionKey.PadRight(32).Substring(0, 32));
        byte[] iv = Encoding.UTF8.GetBytes(encryptionKey.PadRight(16).Substring(0, 16));

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            using (var encryptor = aes.CreateEncryptor())
            using (var ms = new MemoryStream())
            {
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                using (var sw = new StreamWriter(cs))
                {
                    sw.Write(plainText);
                }
                return System.Convert.ToBase64String(ms.ToArray());
            }
        }
    }

    string Decrypt(string cipherText)
    {
        byte[] key = Encoding.UTF8.GetBytes(encryptionKey.PadRight(32).Substring(0, 32));
        byte[] iv = Encoding.UTF8.GetBytes(encryptionKey.PadRight(16).Substring(0, 16));
        byte[] buffer = System.Convert.FromBase64String(cipherText);

        using (Aes aes = Aes.Create())
        {
            aes.Key = key;
            aes.IV = iv;

            using (var decryptor = aes.CreateDecryptor())
            using (var ms = new MemoryStream(buffer))
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (var sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }

    // ========== CLOUD (Firebase - optional) ==========
    void SaveToCloud(SaveData data)
    {
        // TODO: Integrate Firebase Firestore
        // FirebaseFirestore.DefaultInstance.Collection("saves")
        //     .Document(data.playerName).SetJsonAsync(data);
    }

    void LoadFromCloud()
    {
        // TODO: Firebase Firestore read
    }
}

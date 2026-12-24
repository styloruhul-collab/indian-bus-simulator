using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Career & Money System
/// Salary, fares, fines, bus garage, upgrades, promotions
/// </summary>
public class CareerSystem : MonoBehaviour
{
    public static CareerSystem Instance { get; private set; }

    [System.Serializable]
    public class PlayerProfile
    {
        public string playerName = "Driver";
        public int level = 1;
        public int experience = 0;
        public int expToNextLevel = 1000;

        // Money (₹ - Indian Rupees)
        public float wallet = 5000f;         // starting ₹5000
        public float totalEarned = 0f;
        public float totalFares = 0f;
        public float totalFines = 0f;

        // Job
        public DriverRank rank = DriverRank.Trainee;
        public string currentCompany = "KSRTC"; // KSRTC, BEST, DTC, BMTC...
        public int totalTripsCompleted = 0;
        public int perfectTrips = 0;          // no fines, all passengers happy

        // Stats
        public float totalDistanceKm = 0f;
        public float totalDrivingHours = 0f;
        public int totalPassengersCarried = 0;
        public int totalHonks = 0;
        public int totalRedLightsViolated = 0;
        public int totalCrashes = 0;

        // Unlocked
        public List<string> unlockedBuses = new List<string> { "AshokLeylandFalcon" };
        public List<string> unlockedCities = new List<string> { "Delhi" };
        public string currentBusId = "AshokLeylandFalcon";
        public string currentCity = "Delhi";
    }

    public enum DriverRank
    {
        Trainee,        // Training - learn the route
        JuniorDriver,   // Junior - short routes
        Driver,         // Regular driver
        SeniorDriver,   // Senior - express routes
        ExpertDriver,   // Expert - hill routes, night
        Legend,         // Legend - all routes, all buses
        Owner           // Own your own bus! (end game)
    }

    [System.Serializable]
    public class Fine
    {
        public string reason;
        public float amount;
        public int severity; // 1-3
    }

    [System.Serializable]
    public class Achievement
    {
        public string id;
        public string title;
        public string description;
        public float rewardMoney;
        public int rewardExp;
        public bool unlocked;
        public System.Action checkCondition;
    }

    [Header("=== PLAYER DATA ===")]
    public PlayerProfile profile = new PlayerProfile();

    [Header("=== SALARY SETTINGS ===")]
    public float dailySalary = 500f;        // ₹500/day base
    public float salaryPerTrip = 100f;      // ₹100 per completed trip
    public float salaryPerKm = 2f;          // ₹2 per km
    public float bonusPerfectTrip = 500f;   // ₹500 for perfect trip

    [Header("=== FINE AMOUNTS (Indian Traffic) ===")]
    public float fineNoHelmet = 500f;
    public float fineRedLight = 500f;
    public float fineOverSpeed = 1000f;
    public float fineWrongSide = 2000f;
    public float fineAccident = 5000f;
    public float fineNoSeatbelt = 1000f;
    public float finePhoneWhileDriving = 5000f;

    [Header("=== FARE SETTINGS ===")]
    public float minFare = 5f;
    public float farePerKm = 2f;
    public float peakHourMultiplier = 1.5f;
    public float nightMultiplier = 1.8f;
    public float rainMultiplier = 2f;

    [Header("=== BUS PRICES (₹) ===")]
    public Dictionary<string, float> busPrices = new Dictionary<string, float>
    {
        {"AshokLeylandFalcon", 0f},        // starting bus - free
        {"TataUltraCity", 50000f},
        {"BESTDoubleDecker", 200000f},
        {"Volvo9400", 500000f},
        {"ElectricOlectra", 300000f},
        {"SchoolBus", 75000f},
        {"ScaniaMultiAxle", 750000f},
    };

    [Header("=== UPGRADE PRICES ===")]
    public float engineUpgradePrice = 25000f;
    public float brakeUpgradePrice = 15000f;
    public float tyreUpgradePrice = 10000f;
    public float suspensionUpgradePrice = 20000f;
    public float hornUpgradePrice = 5000f;

    [Header("=== ACHIEVEMENTS ===")]
    public Achievement[] achievements;

    // Events
    public System.Action<float> OnMoneyChanged;
    public System.Action<int> OnLevelUp;
    public System.Action<DriverRank> OnRankChanged;
    public System.Action<string> OnAchievementUnlocked;
    public System.Action<Fine> OnFineIssued;

    // Runtime
    private float currentFareMultiplier = 1f;
    private bool tripPerfect = true;
    private float tripDistance;
    private float tripFare;
    private float tripStartTime;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        LoadProfile();
    }

    // ========== MONEY ==========
    public void AddMoney(float amount, string reason)
    {
        profile.wallet += amount;
        profile.totalEarned += amount;
        OnMoneyChanged?.Invoke(profile.wallet);
        BusUIController.Instance?.ShowNotification($"+₹{amount:F0} {reason}");
    }

    public bool SpendMoney(float amount, string reason)
    {
        if (profile.wallet < amount)
        {
            BusUIController.Instance?.ShowNotification($"Insufficient funds! Need ₹{amount:F0}");
            return false;
        }
        profile.wallet -= amount;
        OnMoneyChanged?.Invoke(profile.wallet);
        BusUIController.Instance?.ShowNotification($"-₹{amount:F0} {reason}");
        return true;
    }

    public float GetWallet() => profile.wallet;

    // ========== FARE ==========
    public float CalculateFare(float distanceKm, bool isPeakHour, bool isNight, bool isRaining)
    {
        float fare = minFare + (farePerKm * distanceKm);
        float multiplier = 1f;

        if (isPeakHour) multiplier *= peakHourMultiplier;
        if (isNight) multiplier *= nightMultiplier;
        if (isRaining) multiplier *= rainMultiplier;

        fare *= multiplier;
        fare = Mathf.Ceil(fare / 5f) * 5f; // round to ₹5

        return fare;
    }

    public void CollectFare(float amount)
    {
        tripFare += amount;
        profile.totalFares += amount;
        AddMoney(amount, "Fare collected");
    }

    // ========== FINE ==========
    public void IssueFine(string reason, float amount)
    {
        var fine = new Fine { reason = reason, amount = amount, severity = GetFineSeverity(amount) };
        profile.wallet -= amount;
        profile.totalFines += amount;
        tripPerfect = false;

        OnFineIssued?.Invoke(fine);
        OnMoneyChanged?.Invoke(profile.wallet);
        BusUIController.Instance?.ShowNotification($"🚨 FINE: ₹{amount:F0} - {reason}");
    }

    int GetFineSeverity(float amount)
    {
        if (amount <= 500f) return 1;
        if (amount <= 2000f) return 2;
        return 3;
    }

    // ========== EXPERIENCE & LEVEL ==========
    public void AddExperience(int amount)
    {
        profile.experience += amount;

        while (profile.experience >= profile.expToNextLevel)
        {
            profile.experience -= profile.expToNextLevel;
            profile.level++;
            profile.expToNextLevel = Mathf.RoundToInt(profile.expToNextLevel * 1.3f);

            OnLevelUp?.Invoke(profile.level);
            BusUIController.Instance?.ShowNotification($"🎉 LEVEL UP! Level {profile.level}");

            // Level up rewards
            AddMoney(profile.level * 500f, "Level up bonus!");
            CheckRankPromotion();
        }
    }

    void CheckRankPromotion()
    {
        DriverRank newRank = profile.rank;

        if (profile.level >= 20 && profile.rank == DriverRank.Trainee) newRank = DriverRank.JuniorDriver;
        if (profile.level >= 50 && profile.rank == DriverRank.JuniorDriver) newRank = DriverRank.Driver;
        if (profile.level >= 100 && profile.rank == DriverRank.Driver) newRank = DriverRank.SeniorDriver;
        if (profile.level >= 175 && profile.rank == DriverRank.SeniorDriver) newRank = DriverRank.ExpertDriver;
        if (profile.level >= 250 && profile.rank == DriverRank.ExpertDriver) newRank = DriverRank.Legend;
        if (profile.totalTripsCompleted >= 500 && profile.rank == DriverRank.Legend) newRank = DriverRank.Owner;

        if (newRank != profile.rank)
        {
            profile.rank = newRank;
            OnRankChanged?.Invoke(newRank);
            BusUIController.Instance?.ShowNotification($"⭐ PROMOTED TO: {newRank}!");
            AddMoney(10000f, "Promotion bonus!");
        }
    }

    // ========== TRIP ==========
    public void StartTrip()
    {
        tripDistance = 0f;
        tripFare = 0f;
        tripPerfect = true;
        tripStartTime = Time.time;
    }

    public void CompleteTrip()
    {
        profile.totalTripsCompleted++;
        float tripTime = Time.time - tripStartTime;

        // Salary
        float salary = salaryPerTrip + (tripDistance * salaryPerKm);
        AddMoney(salary, "Trip salary");

        // Perfect trip bonus
        if (tripPerfect)
        {
            profile.perfectTrips++;
            AddMoney(bonusPerfectTrip, "Perfect trip bonus!");
        }

        // Experience
        int exp = Mathf.RoundToInt(tripDistance * 10f) + 50;
        if (tripPerfect) exp += 50;
        AddExperience(exp);

        // Stats
        profile.totalDistanceKm += tripDistance;
        profile.totalDrivingHours += tripTime / 3600f;

        BusUIController.Instance?.ShowNotification(
            $"Trip Complete! Salary: ₹{salary:F0}" +
            (tripPerfect ? " + Perfect Bonus!" : ""));

        SaveProfile();
    }

    public void AddTripDistance(float km) => tripDistance += km;

    // ========== VIOLATIONS ==========
    public void OnRedLightViolation()
    {
        profile.totalRedLightsViolated++;
        IssueFine("Signal Jumping (Red Light)", fineRedLight);
        AddExperience(-20); // lose exp
    }

    public void OnOverSpeed(float speed, float limit)
    {
        if (speed > limit * 1.2f) // 20% over
        {
            IssueFine($"Over Speeding ({Mathf.RoundToInt(speed)} km/h in {limit} zone)", fineOverSpeed);
        }
    }

    public void OnAccident()
    {
        profile.totalCrashes++;
        IssueFine("Accident / Collision", fineAccident);
        tripPerfect = false;
    }

    public void OnWrongSide()
    {
        IssueFine("Driving on Wrong Side", fineWrongSide);
        tripPerfect = false;
    }

    // ========== GARAGE ==========
    public bool BuyBus(string busId)
    {
        if (!busPrices.ContainsKey(busId)) return false;
        if (profile.unlockedBuses.Contains(busId)) return false;

        float price = busPrices[busId];
        if (SpendMoney(price, $"Bought {busId}"))
        {
            profile.unlockedBuses.Add(busId);
            SaveProfile();
            BusUIController.Instance?.ShowNotification($"🚌 New Bus Unlocked: {busId}!");
            return true;
        }
        return false;
    }

    public bool BuyCity(string cityId, float price)
    {
        if (profile.unlockedCities.Contains(cityId)) return false;

        if (SpendMoney(price, $"Unlocked {cityId}"))
        {
            profile.unlockedCities.Add(cityId);
            SaveProfile();
            return true;
        }
        return false;
    }

    public bool UpgradeBus(string upgradeType)
    {
        float price = upgradeType switch
        {
            "Engine" => engineUpgradePrice,
            "Brake" => brakeUpgradePrice,
            "Tyre" => tyreUpgradePrice,
            "Suspension" => suspensionUpgradePrice,
            "Horn" => hornUpgradePrice,
            _ => 10000f
        };

        if (SpendMoney(price, $"{upgradeType} Upgrade"))
        {
            AddExperience(100);
            return true;
        }
        return false;
    }

    // ========== SAVE/LOAD ==========
    public void SaveProfile()
    {
        string json = JsonUtility.ToJson(profile, true);
        PlayerPrefs.SetString("PlayerProfile", json);
        PlayerPrefs.Save();
    }

    public void LoadProfile()
    {
        if (PlayerPrefs.HasKey("PlayerProfile"))
        {
            string json = PlayerPrefs.GetString("PlayerProfile");
            profile = JsonUtility.FromJson<PlayerProfile>(json);
        }
    }

    // ========== QUERIES ==========
    public string GetRankName() => profile.rank.ToString();
    public int GetLevel() => profile.level;
    public float GetExpProgress() => (float)profile.experience / profile.expToNextLevel;
    public int GetUnlockedBusCount() => profile.unlockedBuses.Count;
    public int GetUnlockedCityCount() => profile.unlockedCities.Count;
}

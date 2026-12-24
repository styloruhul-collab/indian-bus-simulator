using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Main Menu System
/// Home, Garage (bus select), City Select, Settings, Career Profile, Shop
/// </summary>
public class MainMenuUI : MonoBehaviour
{
    public static MainMenuUI Instance { get; private set; }

    [System.Serializable]
    public class BusInfo
    {
        public string id;
        public string busName;           // "Ashok Leyland Falcon"
        public string operatorName;      // "KSRTC", "BEST", "DTC"
        public Sprite busIcon;           // thumbnail
        public GameObject busModel;      // 3D preview model
        public float price;              // 0 = free/unlocked
        public bool unlocked;
        public BusSpecs specs;
    }

    [System.Serializable]
    public class BusSpecs
    {
        public float speed;         // km/h
        public float acceleration;  // 0-100 time
        public float braking;       // 0-1
        public float handling;      // 0-1
        public float comfort;       // 0-1
        public int seats;
        public string fuelType;     // "Diesel", "CNG", "Electric"
        public string engine;       // "Ashok Leyland 6-cyl"
    }

    [System.Serializable]
    public class CityInfo
    {
        public string id;
        public string cityName;     // "Mumbai"
        public string state;        // "Maharashtra"
        public Sprite cityMap;      // map preview
        public string[] busRoutes;
        public float unlockPrice;   // 0 = free
        public bool unlocked;
        public string landmark;     // "Gateway of India"
    }

    [System.Serializable]
    public class SettingOption
    {
        public string key;
        public string label;
        public SettingType type;
        public float floatValue;
        public int intValue;
        public bool boolValue;
    }

    public enum SettingType { Toggle, Slider, Dropdown }

    [Header("=== SCREENS (assign all UI panels) ===")]
    public GameObject homeScreen;
    public GameObject garageScreen;
    public GameObject citySelectScreen;
    public GameObject settingsScreen;
    public GameObject profileScreen;
    public GameObject shopScreen;
    public GameObject loadingScreen;
    public GameObject pauseMenu;

    [Header("=== HOME SCREEN ===")]
    public TextMeshProUGUI moneyText;           // ₹ wallet
    public TextMeshProUGUI levelText;           // "Level 12"
    public TextMeshProUGUI rankText;            // "Senior Driver"
    public TextMeshProUGUI playerGreeting;      // "Namaste, Ramesh!"
    public Image levelProgressBar;
    public Button playButton;
    public Button garageButton;
    public Button cityButton;
    public Button settingsButton;
    public Button profileButton;
    public Button shopButton;

    [Header("=== GARAGE (Bus Select) ===")]
    public Transform busListContent;            // scroll list
    public GameObject busCardPrefab;            // UI card for each bus
    public TextMeshProUGUI busNameText;
    public TextMeshProUGUI busOperatorText;
    public TextMeshProUGUI busSpecsText;
    public TextMeshProUGUI busPriceText;
    public Button buyBusButton;
    public Button selectBusButton;
    public GameObject busPreviewModel;          // 3D rotating preview
    public float previewRotationSpeed = 30f;

    [Header("=== CITY SELECT ===")]
    public Transform cityListContent;
    public GameObject cityCardPrefab;
    public TextMeshProUGUI cityNameText;
    public TextMeshProUGUI cityStateText;
    public TextMeshProUGUI cityRoutesText;
    public TextMeshProUGUI cityLandmarkText;
    public TextMeshProUGUI cityPriceText;
    public Button buyCityButton;
    public Button selectCityButton;
    public GameObject cityMapPreview;

    [Header("=== SETTINGS ===")]
    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown controlDropdown;        // Touch, Tilt, Gyro, Gamepad
    public TMP_Dropdown cameraDropdown;
    public Slider sensitivitySlider;
    public Slider volumeSlider;
    public Slider musicSlider;
    public Toggle gyroToggle;
    public Toggle soundToggle;
    public Toggle notificationToggle;
    public TMP_Dropdown hornDropdown;           // Horn melody select
    public TMP_Dropdown languageDropdown;       // Hindi, English, Bengali...

    [Header("=== PROFILE / CAREER ===")]
    public TextMeshProUGUI profileNameText;
    public TextMeshProUGUI profileRankText;
    public TextMeshProUGUI profileLevelText;
    public TextMeshProUGUI profileTripsText;
    public TextMeshProUGUI profileDistanceText;
    public TextMeshProUGUI profilePassengersText;
    public TextMeshProUGUI profileMoneyEarnedText;
    public TextMeshProUGUI profileFineText;
    public Image profileAvatar;

    [Header("=== SHOP ===")]
    public Transform shopContent;
    public GameObject shopItemPrefab;
    public TextMeshProUGUI shopMoneyText;

    [Header("=== LOADING ===")]
    public Slider loadingBar;
    public TextMeshProUGUI loadingText;

    // Data
    private List<BusInfo> allBuses = new List<BusInfo>();
    private List<CityInfo> allCities = new List<CityInfo>();
    private BusInfo selectedBus;
    private CityInfo selectedCity;

    // Events
    public System.Action<BusInfo> OnBusSelected;
    public System.Action<CityInfo> OnCitySelected;
    public System.Action OnPlayPressed;
    public System.Action<string> OnSettingChanged;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        InitializeData();
        ShowScreen("Home");
        UpdateHomeUI();

        // Hook buttons
        if (playButton) playButton.onClick.AddListener(OnPlayClicked);
        if (garageButton) garageButton.onClick.AddListener(() => ShowScreen("Garage"));
        if (cityButton) cityButton.onClick.AddListener(() => ShowScreen("CitySelect"));
        if (settingsButton) settingsButton.onClick.AddListener(() => ShowScreen("Settings"));
        if (profileButton) profileButton.onClick.AddListener(() => ShowScreen("Profile"));
        if (shopButton) shopButton.onClick.AddListener(() => ShowScreen("Shop"));
    }

    void Update()
    {
        // Rotate bus preview in garage
        if (busPreviewModel != null && garageScreen != null && garageScreen.activeSelf)
        {
            busPreviewModel.transform.Rotate(Vector3.up, previewRotationSpeed * Time.deltaTime);
        }
    }

    // ========== DATA INIT ==========
    void InitializeData()
    {
        // All Buses
        allBuses = new List<BusInfo>
        {
            new BusInfo { id="ALFalcon", busName="Ashok Leyland Falcon", operatorName="KSRTC", price=0, unlocked=true,
                specs=new BusSpecs{ speed=80, acceleration=15, braking=0.7f, handling=0.6f, comfort=0.5f, seats=40, fuelType="Diesel", engine="AL 6-cyl 240HP" }},
            new BusInfo { id="TataUltra", busName="Tata Ultra City", operatorName="BMTC", price=50000, unlocked=false,
                specs=new BusSpecs{ speed=85, acceleration=13, braking=0.75f, handling=0.65f, comfort=0.55f, seats=45, fuelType="Diesel", engine="Tata 697" }},
            new BusInfo { id="BESTDD", busName="BEST Double Decker", operatorName="BEST Mumbai", price=200000, unlocked=false,
                specs=new BusSpecs{ speed=60, acceleration=20, braking=0.6f, handling=0.45f, comfort=0.6f, seats=60, fuelType="Diesel", engine="AL H-series" }},
            new BusInfo { id="EicherSky", busName="Eicher Skyline", operatorName="DTC Delhi", price=75000, unlocked=false,
                specs=new BusSpecs{ speed=82, acceleration=14, braking=0.72f, handling=0.62f, comfort=0.52f, seats=42, fuelType="CNG", engine="Eicher E494" }},
            new BusInfo { id="Volvo9400", busName="Volvo 9400 Multi-Axle", operatorName="Private Travels", price=500000, unlocked=false,
                specs=new BusSpecs{ speed=100, acceleration=10, braking=0.9f, handling=0.7f, comfort=0.95f, seats=50, fuelType="Diesel", engine="Volvo D11K" }},
            new BusInfo { id="OlectraK9", busName="Olectra K9 Electric", operatorName="TSRTC", price=300000, unlocked=false,
                specs=new BusSpecs{ speed=75, acceleration=8, braking=0.85f, handling=0.7f, comfort=0.8f, seats=35, fuelType="Electric", engine="Electric 200kW" }},
            new BusInfo { id="Scania", busName="Scania Metrolink", operatorName="VRL Travels", price=750000, unlocked=false,
                specs=new BusSpecs{ speed=110, acceleration=9, braking=0.92f, handling=0.68f, comfort=0.98f, seats=52, fuelType="Diesel", engine="Scania DC13" }},
        };

        // All Cities
        allCities = new List<CityInfo>
        {
            new CityInfo { id="Delhi", cityName="Delhi", state="NCT of Delhi", unlockPrice=0, unlocked=true,
                busRoutes={"Ring Road", "Connaught Place", "ISBT Kashmiri Gate", "Dwarka", "Rajouri Garden"},
                landmark="India Gate" },
            new CityInfo { id="Mumbai", cityName="Mumbai", state="Maharashtra", unlockPrice=100000, unlocked=false,
                busRoutes={"Marine Drive", "Bandra-Worli", "Colaba", "Andheri", "Dadar"},
                landmark="Gateway of India" },
            new CityInfo { id="Kolkata", cityName="Kolkata", state="West Bengal", unlockPrice=75000, unlocked=false,
                busRoutes={"Howrah Bridge", "Park Street", "Esplanade", "Salt Lake", "Shyambazar"},
                landmark="Howrah Bridge" },
            new CityInfo { id="Bangalore", cityName="Bangalore", state="Karnataka", unlockPrice=75000, unlocked=false,
                busRoutes={"MG Road", "Silk Board", "Whitefield", "Majestic", "Electronic City"},
                landmark="Vidhana Soudha" },
            new CityInfo { id="Chennai", cityName="Chennai", state="Tamil Nadu", unlockPrice=75000, unlocked=false,
                busRoutes={"Marina Beach", "Anna Nagar", "T. Nagar", "Central Station", "Guindy"},
                landmark="Marina Beach" },
            new CityInfo { id="Hyderabad", cityName="Hyderabad", state="Telangana", unlockPrice=75000, unlocked=false,
                busRoutes={"Charminar", "HITEC City", "Banjara Hills", "Secunderabad", "Gachibowli"},
                landmark="Charminar" },
            new CityInfo { id="Pune", cityName="Pune", state="Maharashtra", unlockPrice=50000, unlocked=false,
                busRoutes={"FC Road", "Kothrud", "Hinjewadi", "Camp", "Shivajinagar"},
                landmark="Shaniwar Wada" },
            new CityInfo { id="Jaipur", cityName="Jaipur", state="Rajasthan", unlockPrice=50000, unlocked=false,
                busRoutes={"Hawa Mahal", "City Palace", "Amber Fort", "Jal Mahal", "Bapu Bazaar"},
                landmark="Hawa Mahal" },
        };

        // Load unlock state from save
        if (CareerSystem.Instance != null)
        {
            foreach (var b in allBuses)
                b.unlocked = CareerSystem.Instance.profile.unlockedBuses.Contains(b.id);
            foreach (var c in allCities)
                c.unlocked = CareerSystem.Instance.profile.unlockedCities.Contains(c.id);
        }
    }

    // ========== SCREEN NAVIGATION ==========
    public void ShowScreen(string screenName)
    {
        // Hide all
        if (homeScreen) homeScreen.SetActive(false);
        if (garageScreen) garageScreen.SetActive(false);
        if (citySelectScreen) citySelectScreen.SetActive(false);
        if (settingsScreen) settingsScreen.SetActive(false);
        if (profileScreen) profileScreen.SetActive(false);
        if (shopScreen) shopScreen.SetActive(false);

        // Show target
        switch (screenName)
        {
            case "Home":
                if (homeScreen) homeScreen.SetActive(true);
                UpdateHomeUI();
                break;
            case "Garage":
                if (garageScreen) garageScreen.SetActive(true);
                PopulateGarage();
                break;
            case "CitySelect":
                if (citySelectScreen) citySelectScreen.SetActive(true);
                PopulateCitySelect();
                break;
            case "Settings":
                if (settingsScreen) settingsScreen.SetActive(true);
                break;
            case "Profile":
                if (profileScreen) profileScreen.SetActive(true);
                UpdateProfileUI();
                break;
            case "Shop":
                if (shopScreen) shopScreen.SetActive(true);
                PopulateShop();
                break;
        }
    }

    // ========== HOME ==========
    void UpdateHomeUI()
    {
        if (CareerSystem.Instance == null) return;

        var profile = CareerSystem.Instance.profile;
        if (moneyText) moneyText.text = $"₹{profile.wallet:N0}";
        if (levelText) levelText.text = $"Lv.{profile.level}";
        if (rankText) rankText.text = profile.rank.ToString();
        if (levelProgressBar) levelProgressBar.fillAmount = CareerSystem.Instance.GetExpProgress();
        if (playerGreeting) playerGreeting.text = $"Namaste, {profile.playerName}! 🙏";
    }

    // ========== GARAGE ==========
    void PopulateGarage()
    {
        // Clear list
        foreach (Transform child in busListContent)
            Destroy(child.gameObject);

        foreach (var bus in allBuses)
        {
            GameObject card = Instantiate(busCardPrefab, busListContent);
            // Setup card UI
            var texts = card.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length >= 2)
            {
                texts[0].text = bus.busName;
                texts[1].text = bus.unlocked ? "✅ Owned" : $"₹{bus.price:N0}";
            }

            // Click to select
            Button btn = card.GetComponent<Button>();
            if (btn != null)
            {
                BusInfo captured = bus;
                btn.onClick.AddListener(() => SelectBus(captured));
            }
        }

        // Select first bus
        if (allBuses.Count > 0) SelectBus(allBuses[0]);
    }

    void SelectBus(BusInfo bus)
    {
        selectedBus = bus;
        OnBusSelected?.Invoke(bus);

        if (busNameText) busNameText.text = bus.busName;
        if (busOperatorText) busOperatorText.text = bus.operatorName;
        if (busSpecsText)
            busSpecsText.text = $"Speed: {bus.specs.speed} km/h\n" +
                               $"Engine: {bus.specs.engine}\n" +
                               $"Fuel: {bus.specs.fuelType}\n" +
                               $"Seats: {bus.specs.seats}\n" +
                               $"Comfort: {bus.specs.comfort * 100}%";
        if (busPriceText)
            busPriceText.text = bus.unlocked ? "OWNED" : $"₹{bus.price:N0}";

        // Show/hide buy button
        if (buyBusButton) buyBusButton.gameObject.SetActive(!bus.unlocked);
        if (selectBusButton) selectBusButton.gameObject.SetActive(bus.unlocked);
    }

    public void OnBuyBusClicked()
    {
        if (selectedBus == null || CareerSystem.Instance == null) return;

        if (CareerSystem.Instance.BuyBus(selectedBus.id))
        {
            selectedBus.unlocked = true;
            SelectBus(selectedBus); // refresh UI
        }
    }

    public void OnSelectBusClicked()
    {
        if (selectedBus == null) return;

        if (CareerSystem.Instance != null)
            CareerSystem.Instance.profile.currentBusId = selectedBus.id;

        BusUIController.Instance?.ShowNotification($"Selected: {selectedBus.busName}");
        ShowScreen("Home");
    }

    // ========== CITY SELECT ==========
    void PopulateCitySelect()
    {
        foreach (Transform child in cityListContent)
            Destroy(child.gameObject);

        foreach (var city in allCities)
        {
            GameObject card = Instantiate(cityCardPrefab, cityListContent);
            var texts = card.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length >= 2)
            {
                texts[0].text = city.cityName;
                texts[1].text = city.unlocked ? "✅ Open" : $"₹{city.unlockPrice:N0}";
            }

            Button btn = card.GetComponent<Button>();
            if (btn != null)
            {
                CityInfo captured = city;
                btn.onClick.AddListener(() => SelectCity(captured));
            }
        }

        if (allCities.Count > 0) SelectCity(allCities[0]);
    }

    void SelectCity(CityInfo city)
    {
        selectedCity = city;
        OnCitySelected?.Invoke(city);

        if (cityNameText) cityNameText.text = city.cityName;
        if (cityStateText) cityStateText.text = city.state;
        if (cityRoutesText)
            cityRoutesText.text = $"Routes: {city.busRoutes.Length}\n" +
                                  string.Join(", ", city.busRoutes);
        if (cityLandmarkText) cityLandmarkText.text = $"Landmark: {city.landmark}";
        if (cityPriceText) cityPriceText.text = city.unlocked ? "UNLOCKED" : $"₹{city.unlockPrice:N0}";

        if (buyCityButton) buyCityButton.gameObject.SetActive(!city.unlocked);
        if (selectCityButton) selectCityButton.gameObject.SetActive(city.unlocked);
    }

    public void OnBuyCityClicked()
    {
        if (selectedCity == null || CareerSystem.Instance == null) return;

        if (CareerSystem.Instance.BuyCity(selectedCity.id, selectedCity.unlockPrice))
        {
            selectedCity.unlocked = true;
            SelectCity(selectedCity);
        }
    }

    public void OnSelectCityClicked()
    {
        if (selectedCity == null) return;

        if (CareerSystem.Instance != null)
            CareerSystem.Instance.profile.currentCity = selectedCity.id;

        BusUIController.Instance?.ShowNotification($"City: {selectedCity.cityName} selected");
        ShowScreen("Home");
    }

    // ========== SETTINGS ==========
    public void OnQualityChanged(int index)
    {
        QualitySettings.SetQualityLevel(index);
        OnSettingChanged?.Invoke("Quality");
    }

    public void OnControlSchemeChanged(int index)
    {
        // 0=Touch, 1=Tilt, 2=Gyro, 3=Gamepad
        if (BusInputHandler.Instance != null)
        {
            var handler = FindObjectOfType<BusInputHandler>();
            if (handler != null)
            {
                handler.activeScheme = (BusInputHandler.ControlScheme)index;
            }
        }

        // Handle gyro specifically
        if (GyroControl.Instance != null)
        {
            if (index == 1 || index == 2)
                GyroControl.Instance.SetMode(GyroControl.GyroMode.TiltSteerWithGasBrake);
            else
                GyroControl.Instance.SetMode(GyroControl.GyroMode.Off);
        }

        OnSettingChanged?.Invoke("Control");
    }

    public void OnGyroToggled(bool enabled)
    {
        if (GyroControl.Instance != null)
        {
            GyroControl.Instance.SetMode(enabled ?
                GyroControl.GyroMode.TiltSteerWithGasBrake :
                GyroControl.GyroMode.Off);
        }
    }

    public void OnHornChanged(int index)
    {
        if (BusHornSystem.Instance != null)
        {
            BusHornSystem.Instance.SetMelody((BusHornSystem.HornMelody)index);
        }
    }

    public void OnVolumeChanged(float value)
    {
        AudioListener.volume = value;
    }

    public void OnSensitivityChanged(float value)
    {
        if (GyroControl.Instance != null)
        {
            // sensitivity stored via reflection or public field
            var gyro = GyroControl.Instance;
            gyro.SendMessage("SetSensitivity", value, SendMessageOptions.DontRequireReceiver);
        }
    }

    // ========== PROFILE ==========
    void UpdateProfileUI()
    {
        if (CareerSystem.Instance == null) return;

        var p = CareerSystem.Instance.profile;
        if (profileNameText) profileNameText.text = p.playerName;
        if (profileRankText) profileRankText.text = p.rank.ToString();
        if (profileLevelText) profileLevelText.text = $"Level {p.level}";
        if (profileTripsText) profileTripsText.text = $"{p.totalTripsCompleted} Trips";
        if (profileDistanceText) profileDistanceText.text = $"{p.totalDistanceKm:F0} km";
        if (profilePassengersText) profilePassengersText.text = $"{p.totalPassengersCarried} Passengers";
        if (profileMoneyEarnedText) profileMoneyEarnedText.text = $"₹{p.totalEarned:N0}";
        if (profileFineText) profileFineText.text = $"₹{p.totalFines:N0} in fines";
    }

    // ========== SHOP ==========
    void PopulateShop()
    {
        if (shopMoneyText && CareerSystem.Instance != null)
            shopMoneyText.text = $"₹{CareerSystem.Instance.GetWallet():N0}";

        // Clear and populate shop items
        foreach (Transform child in shopContent)
            Destroy(child.gameObject);

        // Example shop items
        string[][] items = {
            new[] { "Remove Ads", "₹299", "Remove all advertisements" },
            new[] { "Gold Coins 1000", "₹99", "Premium currency" },
            new[] { "VIP Monthly Pass", "₹199", "2x earnings + exclusive buses" },
            new[] { "Double Decker Pack", "₹149", "Unlock 3 double deckers" },
            new[] { "Horn Pack", "₹49", "5 new Indian horn tunes" },
        };

        foreach (var item in items)
        {
            GameObject card = Instantiate(shopItemPrefab, shopContent);
            var texts = card.GetComponentsInChildren<TextMeshProUGUI>();
            if (texts.Length >= 3)
            {
                texts[0].text = item[0];
                texts[1].text = item[1];
                texts[2].text = item[2];
            }
        }
    }

    // ========== PLAY ==========
    void OnPlayClicked()
    {
        OnPlayPressed?.Invoke();

        // Show loading
        if (loadingScreen) loadingScreen.SetActive(true);
        if (homeScreen) homeScreen.SetActive(false);

        StartCoroutine(LoadGameScene());
    }

    System.Collections.IEnumerator LoadGameScene()
    {
        string cityName = selectedCity != null ? selectedCity.cityName : "Delhi";
        string sceneName = $"City_{cityName}";

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            if (loadingBar) loadingBar.fillAmount = asyncLoad.progress;
            if (loadingText) loadingText.text = $"Loading {cityName}... {Mathf.RoundToInt(asyncLoad.progress * 100)}%";
            yield return null;
        }

        if (loadingBar) loadingBar.fillAmount = 1f;
        if (loadingText) loadingText.text = "Ready! Tap to Start";

        // Wait for tap or auto-start
        yield return new WaitForSeconds(0.5f);
        asyncLoad.allowSceneActivation = true;
    }

    // ========== UTILITY ==========
    public void QuitGame()
    {
        if (CareerSystem.Instance != null)
            CareerSystem.Instance.SaveProfile();
        Application.Quit();
    }
}

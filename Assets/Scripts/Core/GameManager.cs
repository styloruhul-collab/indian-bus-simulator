using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// INDIAN BUS SIMULATOR - Game Manager
/// Master controller - handles game state, scene loading, pause, app lifecycle
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState { Loading, Menu, Playing, Paused, GameOver }

    [Header("=== GAME STATE ===")]
    public GameState currentState = GameState.Loading;
    public string currentCity = "Delhi";
    public string currentBusId = "ALFalcon";

    [Header("=== SCENE NAMES ===")]
    public string menuScene = "MainMenu";
    public string[] cityScenes = { "City_Delhi", "City_Mumbai", "City_Kolkata", "City_Bangalore", "City_Chennai", "City_Hyderabad" };

    [Header("=== GAMEPLAY SETTINGS ===")]
    public bool isTrainingMode = false;
    public bool isFreeRoam = false;
    public float gameTimeScale = 1f;
    public int currentRouteIndex = 0;

    // Events
    public System.Action<GameState> OnStateChanged;
    public System.Action<string> OnCityLoaded;
    public System.Action OnGamePaused;
    public System.Action OnGameResumed;

    // References
    private BusController playerBus;
    private GPSNavigation navigation;
    private PassengerSystem passengers;
    private CareerSystem career;

    void Awake()
    {
        // Singleton - persist across scenes
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Settings
        Application.targetFrameRate = 120; // Target 120 FPS
        QualitySettings.vSyncCount = 0;    // Unlock frame rate
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }

    void Start()
    {
        // Load save data
        if (CareerSystem.Instance != null)
        {
            career = CareerSystem.Instance;
            currentCity = career.profile.currentCity;
            currentBusId = career.profile.currentBusId;
        }

        // Register scene loaded callback
        SceneManager.sceneLoaded += OnSceneLoaded;

        // Start in menu
        ChangeState(GameState.Menu);
    }

    void Update()
    {
        // Pause with ESC / Back button
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Escape))
        {
            if (currentState == GameState.Playing)
                PauseGame();
            else if (currentState == GameState.Paused)
                ResumeGame();
        }
    }

    // ========== STATE MANAGEMENT ==========
    public void ChangeState(GameState newState)
    {
        GameState oldState = currentState;
        currentState = newState;

        switch (newState)
        {
            case GameState.Menu:
                Time.timeScale = 1f;
                break;
            case GameState.Playing:
                Time.timeScale = 1f;
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                break;
            case GameState.GameOver:
                Time.timeScale = 0f;
                break;
        }

        OnStateChanged?.Invoke(newState);
        Debug.Log($"Game State: {oldState} → {newState}");
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;
        ChangeState(GameState.Paused);
        OnGamePaused?.Invoke();
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;
        ChangeState(GameState.Playing);
        OnGameResumed?.Invoke();
    }

    // ========== SCENE LOADING ==========
    public void LoadCity(string cityName)
    {
        currentCity = cityName;
        ChangeState(GameState.Loading);
        StartCoroutine(LoadCityAsync(cityName));
    }

    IEnumerator LoadCityAsync(string cityName)
    {
        string sceneName = $"City_{cityName}";
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        if (asyncLoad == null)
        {
            Debug.LogError($"Scene not found: {sceneName}");
            ChangeState(GameState.Menu);
            yield break;
        }

        asyncLoad.allowSceneActivation = false;

        while (asyncLoad.progress < 0.9f)
        {
            yield return null;
        }

        asyncLoad.allowSceneActivation = true;

        // Wait for scene to fully load
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        OnCityLoaded?.Invoke(cityName);
        ChangeState(GameState.Playing);
    }

    public void LoadMenu()
    {
        ChangeState(GameState.Loading);
        SceneManager.LoadScene(menuScene);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Find references in new scene
        playerBus = FindObjectOfType<BusController>();
        navigation = FindObjectOfType<GPSNavigation>();
        passengers = FindObjectOfType<PassengerSystem>();

        Debug.Log($"Scene loaded: {scene.name}");
    }

    // ========== QUIT ==========
    public void QuitGame()
    {
        if (career != null)
            career.SaveProfile();

        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && career != null)
            career.SaveProfile();
    }

    void OnApplicationQuit()
    {
        if (career != null)
            career.SaveProfile();
    }

    // ========== QUERIES ==========
    public GameState GetState() => currentState;
    public bool IsPlaying() => currentState == GameState.Playing;
    public BusController GetPlayerBus() => playerBus;
    public string GetCurrentCity() => currentCity;
}

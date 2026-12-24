using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Minimap System
/// Full-screen map + minimap with route, stops, player position
/// Shows all bus stops, current location, next stop direction
/// </summary>
public class MinimapSystem : MonoBehaviour
{
    public static MinimapSystem Instance { get; private set; }

    [System.Serializable]
    public class MapMarker
    {
        public string id;
        public string label;
        public MarkerType type;
        public Vector3 worldPosition;
        public RectTransform uiElement;
        public Sprite icon;
        public bool isActive = true;
    }

    public enum MarkerType { BusStop, CurrentStop, Destination, Player, Garage, Traffic, POI }

    [Header("=== MINIMAP (small corner map) ===")]
    public RectTransform minimapContainer;
    public RawImage minimapImage;
    public Camera minimapCamera;
    public float minimapSize = 100f;         // world units visible
    public float minimapHeight = 80f;        // camera height
    public RectTransform minimapPlayerIcon;
    public RectTransform minimapRouteLine;
    public bool rotateWithPlayer = true;     // map rotates or north-up

    [Header("=== FULL MAP (opened with M key) ===")]
    public GameObject fullMapPanel;
    public RawImage fullMapImage;
    public Camera fullMapCamera;
    public RectTransform fullMapContainer;
    public RectTransform fullMapPlayerIcon;
    public ScrollRect fullMapScrollRect;
    public float fullMapZoom = 200f;
    public float minZoom = 50f;
    public float maxZoom = 500f;
    public Slider zoomSlider;

    [Header("=== MARKER PREFABS ===")]
    public GameObject markerPrefab;          // generic map pin
    public GameObject busStopPrefab;         // bus stop icon
    public GameObject playerPrefab;          // player arrow    public GameObject routeLinePrefab;      // line segment

    [Header("=== MARKER ICONS ===")]
    public Sprite busStopIcon;
    public Sprite currentStopIcon;
    public Sprite destinationIcon;
    public Sprite playerIcon;
    public Sprite garageIcon;

    [Header("=== ROUTE DATA ===")]
    public GPSNavigation navigation;
    public Transform[] routeWaypoints;
    public Color routeColor = Color.yellow;
    public Color completedRouteColor = Color.gray;
    public float routeLineWidth = 3f;

    [Header("=== PLAYER ===")]
    public BusController playerBus;

    // Runtime
    private List<MapMarker> markers = new List<MapMarker>();
    private List<Image> routeLineSegments = new List<Image>();
    private bool fullMapOpen = false;
    private float currentZoom;

    // Events
    public System.Action OnFullMapOpened;
    public System.Action OnFullMapClosed;
    public System.Action<MapMarker> OnMarkerClicked;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (playerBus == null) playerBus = FindObjectOfType<BusController>();
        if (navigation == null) navigation = FindObjectOfType<GPSNavigation>();

        currentZoom = fullMapZoom;
        if (fullMapPanel) fullMapPanel.SetActive(false);

        // Create route line
        CreateRouteLine();

        // Subscribe to navigation events
        if (navigation != null)
        {
            navigation.OnNextStopChanged += OnNextStopChanged;
            navigation.OnArrivedAtStop += OnArrivedAtStop;
        }
    }

    void Update()
    {
        UpdateMinimap();
        if (fullMapOpen) UpdateFullMap();

        // Toggle full map with M key
        if (Input.GetKeyDown(KeyCode.M))
            ToggleFullMap();
    }

    // ========== MINIMAP ==========
    void UpdateMinimap()
    {
        if (minimapCamera == null || playerBus == null) return;

        // Position camera above player
        Vector3 camPos = playerBus.transform.position + Vector3.up * minimapHeight;
        minimapCamera.transform.position = camPos;

        if (rotateWithPlayer)
        {
            // Rotate map with player heading
            minimapCamera.transform.rotation = Quaternion.Euler(90, playerBus.transform.eulerAngles.y, 0);
        }
        else
        {
            // North-up (fixed)
            minimapCamera.transform.rotation = Quaternion.Euler(90, 0, 0);
        }

        // Camera size based on speed (zoom out when fast)
        float speedFactor = Mathf.Clamp01(playerBus.speedKmh / 80f);
        minimapCamera.orthographicSize = minimapSize * (0.8f + speedFactor * 0.4f);

        // Update player icon rotation
        if (minimapPlayerIcon != null)
        {
            float angle = rotateWithPlayer ? 0 : -playerBus.transform.eulerAngles.y;
            minimapPlayerIcon.localRotation = Quaternion.Euler(0, 0, angle);
        }
    }

    // ========== FULL MAP ==========
    public void ToggleFullMap()
    {
        if (fullMapOpen) CloseFullMap();
        else OpenFullMap();
    }

    public void OpenFullMap()
    {
        if (fullMapPanel == null) return;
        fullMapOpen = true;
        fullMapPanel.SetActive(true);

        // Pause game while map is open (optional)
        // Time.timeScale = 0f;

        // Position camera to show whole route
        if (fullMapCamera != null && routeWaypoints != null && routeWaypoints.Length > 0)
        {
            Vector3 center = Vector3.zero;
            foreach (var wp in routeWaypoints)
                if (wp != null) center += wp.position;
            center /= routeWaypoints.Length;

            fullMapCamera.transform.position = center + Vector3.up * currentZoom;
            fullMapCamera.orthographicSize = currentZoom * 0.5f;
        }

        OnFullMapOpened?.Invoke();
    }

    public void CloseFullMap()
    {
        if (fullMapPanel == null) return;
        fullMapOpen = false;
        fullMapPanel.SetActive(false);
        // Time.timeScale = 1f;
        OnFullMapClosed?.Invoke();
    }

    void UpdateFullMap()
    {
        if (fullMapCamera == null || playerBus == null) return;

        // Follow player on full map
        Vector3 camPos = playerBus.transform.position + Vector3.up * currentZoom;
        fullMapCamera.transform.position = Vector3.Lerp(
            fullMapCamera.transform.position, camPos, 5f * Time.deltaTime);
        fullMapCamera.orthographicSize = currentZoom * 0.5f;

        // Update zoom from slider
        if (zoomSlider != null)
            currentZoom = Mathf.Lerp(minZoom, maxZoom, zoomSlider.value);

        // Mouse scroll zoom
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            currentZoom = Mathf.Clamp(currentZoom - scroll * 50f, minZoom, maxZoom);
            if (zoomSlider != null)
                zoomSlider.value = Mathf.InverseLerp(minZoom, maxZoom, currentZoom);
        }

        // Update player icon on full map
        if (fullMapPlayerIcon != null)
        {
            fullMapPlayerIcon.localRotation = Quaternion.Euler(0, 0, -playerBus.transform.eulerAngles.y);
        }
    }

    // ========== ROUTE LINE ==========
    void CreateRouteLine()
    {
        if (routeWaypoints == null || routeWaypoints.Length < 2) return;
        if (minimapRouteLine == null) return;

        // Create line segments between waypoints
        for (int i = 0; i < routeWaypoints.Length - 1; i++)
        {
            if (routeWaypoints[i] == null || routeWaypoints[i + 1] == null) continue;

            GameObject segment = new GameObject($"RouteSegment_{i}");
            segment.transform.SetParent(minimapRouteLine, false);

            Image lineImg = segment.AddComponent<Image>();
            lineImg.color = routeColor;
            lineImg.raycastTarget = false;

            routeLineSegments.Add(lineImg);
        }
    }

    void UpdateRouteLine()
    {
        if (routeWaypoints == null || playerBus == null) return;

        // Calculate which segments are completed
        int currentWpIndex = GetCurrentWaypointIndex();

        for (int i = 0; i < routeLineSegments.Count && i < routeWaypoints.Length - 1; i++)
        {
            if (routeLineSegments[i] == null) continue;

            // Completed segments = gray, upcoming = yellow
            if (i < currentWpIndex)
                routeLineSegments[i].color = completedRouteColor;
            else
                routeLineSegments[i].color = routeColor;
        }
    }

    int GetCurrentWaypointIndex()
    {
        if (routeWaypoints == null || playerBus == null) return 0;

        int nearest = 0;
        float minDist = float.MaxValue;

        for (int i = 0; i < routeWaypoints.Length; i++)
        {
            if (routeWaypoints[i] == null) continue;
            float dist = Vector3.Distance(playerBus.transform.position, routeWaypoints[i].position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = i;
            }
        }

        return nearest;
    }

    // ========== MARKERS ==========
    public MapMarker AddMarker(string id, string label, MarkerType type, Vector3 worldPos)
    {
        MapMarker marker = new MapMarker
        {
            id = id,
            label = label,
            type = type,
            worldPosition = worldPos
        };

        // Create UI element
        GameObject markerObj = Instantiate(markerPrefab, fullMapContainer);
        markerObj.name = $"Marker_{label}";

        // Set icon based on type
        Image icon = markerObj.GetComponent<Image>();
        if (icon != null)
        {
            icon.sprite = GetIconForType(type);
            icon.raycastTarget = true;
        }

        // Add click handler
        Button btn = markerObj.GetComponent<Button>();
        if (btn != null)
        {
            MapMarker captured = marker;
            btn.onClick.AddListener(() => OnMarkerClicked?.Invoke(captured));
        }

        marker.uiElement = markerObj.GetComponent<RectTransform>();
        markers.Add(marker);

        return marker;
    }

    public void RemoveMarker(string id)
    {
        MapMarker marker = markers.Find(m => m.id == id);
        if (marker != null && marker.uiElement != null)
        {
            Destroy(marker.uiElement.gameObject);
            markers.Remove(marker);
        }
    }

    public void UpdateMarkerPosition(string id, Vector3 worldPos)
    {
        MapMarker marker = markers.Find(m => m.id == id);
        if (marker != null)
        {
            marker.worldPosition = worldPos;
            if (marker.uiElement != null)
            {
                // Convert world to screen position
                Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPos);
                marker.uiElement.position = screenPos;
            }
        }
    }

    Sprite GetIconForType(MarkerType type)
    {
        switch (type)
        {
            case MarkerType.BusStop: return busStopIcon;
            case MarkerType.CurrentStop: return currentStopIcon;
            case MarkerType.Destination: return destinationIcon;
            case MarkerType.Player: return playerIcon;
            case MarkerType.Garage: return garageIcon;
            default: return busStopIcon;
        }
    }

    // ========== EVENT HANDLERS ==========
    void OnNextStopChanged(GPSNavigation.RouteStop stop)
    {
        // Update current stop marker
        UpdateMarker("current_stop", stop.stopName, stop.stopPoint.position);
    }

    void OnArrivedAtStop(GPSNavigation.RouteStop stop)
    {
        // Change marker type to completed
        MapMarker marker = markers.Find(m => m.id == "current_stop");
        if (marker != null && marker.uiElement != null)
        {
            Image icon = marker.uiElement.GetComponent<Image>();
            if (icon != null)
                icon.sprite = destinationIcon;
        }
    }

    void Update(string _) { } // prevent warning

    // ========== QUERIES ==========
    public bool IsFullMapOpen() => fullMapOpen;
    public float GetZoom() => currentZoom;
    public int GetMarkerCount() => markers.Count;

    public void SetZoom(float zoom)
    {
        currentZoom = Mathf.Clamp(zoom, minZoom, maxZoom);
    }

    public void ZoomIn() => SetZoom(currentZoom - 30f);
    public void ZoomOut() => SetZoom(currentZoom + 30f);

    public void CenterOnPlayer()
    {
        if (playerBus == null || fullMapCamera == null) return;
        Vector3 pos = playerBus.transform.position;
        fullMapCamera.transform.position = pos + Vector3.up * currentZoom;
    }
}

using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - GPS Navigation System
/// Turn-by-turn route guidance, minimap, next stop display
/// Like Google Maps but for bus routes
/// </summary>
public class GPSNavigation : MonoBehaviour
{
    public static GPSNavigation Instance { get; private set; }

    [System.Serializable]
    public class RouteStop
    {
        public string stopName;
        public Transform stopPoint;
        public bool isTerminal;        // start/end depot
        public float distanceFromStart; // km
        public int passengersToDrop;
        public int passengersToBoard;
    }

    public enum TurnType { Straight, Left, Right, UTurn, Roundabout, Destination }

    [System.Serializable]
    public class TurnInstruction
    {
        public TurnType type;
        public float distance;      // meters to turn
        public string roadName;
        public Vector3 turnPoint;
        public float angle;         // degrees for arrow rotation
    }

    [Header("=== ROUTE DATA ===")]
    public string routeName = "Route 42 - Howrah to Salt Lake";
    public string busNumber = "WB-1234";
    public RouteStop[] stops;          // ordered list of stops
    public Transform[] routeWaypoints; // path to follow

    [Header("=== NAVIGATION SETTINGS ===")]
    public float arrivalRadius = 15f;     // meters to count as "arrived"
    public float nextStopAlertRadius = 100f;
    public bool announceNextStop = true;
    public bool showTurnByTurn = true;

    [Header("=== UI REFERENCES ===")]
    public UnityEngine.UI.Text routeNameText;
    public UnityEngine.UI.Text nextStopText;
    public UnityEngine.UI.Text distanceText;
    public UnityEngine.UI.Text etaText;
    public UnityEngine.UI.Text turnInstructionText;
    public UnityEngine.UI.Image turnArrowImage;
    public UnityEngine.UI.Image progressFill;  // route progress bar
    public UnityEngine.UI.RawImage minimapCamera;
    public RectTransform minimapPlayerMarker;
    public RectTransform minimapRouteLine;
    public RectTransform gpsArrow;           // big arrow on screen

    [Header("=== MINIMAP CAMERA ===")]
    public Camera minimapCameraComponent;
    public float minimapSize = 80f;

    [Header("=== PLAYER ===")]
    public BusController playerBus;

    // Runtime state
    private int currentStopIndex = 0;
    private int currentWaypointIndex = 0;
    private float totalRouteDistance;
    private float distanceCovered;
    private float distanceToNextStop;
    private float etaMinutes;
    private List<TurnInstruction> turnInstructions = new List<TurnInstruction>();
    private int currentTurnIndex = 0;

    // Events
    public System.Action<RouteStop> OnArrivedAtStop;
    public System.Action<RouteStop> OnNextStopChanged;
    public System.Action<string> OnNavigationAnnouncement;
    public System.Action OnRouteCompleted;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (playerBus == null) playerBus = FindObjectOfType<BusController>();

        CalculateRoute();
        GenerateTurnInstructions();
        UpdateUI();

        if (stops != null && stops.Length > 0)
            OnNextStopChanged?.Invoke(stops[currentStopIndex]);
    }

    void Update()
    {
        if (playerBus == null || stops == null || stops.Length == 0) return;

        UpdateNavigation();
        UpdateMinimap();
        UpdateUI();
    }

    // ========== ROUTE CALCULATION ==========
    void CalculateRoute()
    {
        if (stops == null || stops.Length < 2) return;

        totalRouteDistance = 0f;
        for (int i = 1; i < stops.Length; i++)
        {
            if (stops[i].stopPoint != null && stops[i - 1].stopPoint != null)
            {
                float dist = Vector3.Distance(stops[i - 1].stopPoint.position, stops[i].stopPoint.position);
                stops[i].distanceFromStart = stops[i - 1].distanceFromStart + (dist / 1000f);
                totalRouteDistance += dist / 1000f;
            }
        }
    }

    void GenerateTurnInstructions()
    {
        turnInstructions.Clear();
        if (routeWaypoints == null || routeWaypoints.Length < 3) return;

        for (int i = 1; i < routeWaypoints.Length - 1; i++)
        {
            if (routeWaypoints[i - 1] == null || routeWaypoints[i] == null || routeWaypoints[i + 1] == null)
                continue;

            Vector3 prev = routeWaypoints[i - 1].position;
            Vector3 curr = routeWaypoints[i].position;
            Vector3 next = routeWaypoints[i + 1].position;

            Vector3 dirIn = (curr - prev).normalized;
            Vector3 dirOut = (next - curr).normalized;
            float angle = Vector3.SignedAngle(dirIn, dirOut, Vector3.up);

            TurnType type;
            if (Mathf.Abs(angle) < 15f) type = TurnType.Straight;
            else if (angle > 0) type = TurnType.Right;
            else type = TurnType.Left;

            if (Mathf.Abs(angle) > 150f) type = TurnType.UTurn;

            if (type != TurnType.Straight) // only add actual turns
            {
                turnInstructions.Add(new TurnInstruction
                {
                    type = type,
                    distance = Vector3.Distance(curr, next),
                    roadName = $"Road {i}",
                    turnPoint = curr,
                    angle = angle
                });
            }
        }

        // Add destination
        if (stops.Length > 0 && stops[stops.Length - 1].stopPoint != null)
        {
            turnInstructions.Add(new TurnInstruction
            {
                type = TurnType.Destination,
                distance = 0,
                roadName = stops[stops.Length - 1].stopName,
                turnPoint = stops[stops.Length - 1].stopPoint.position
            });
        }
    }

    // ========== NAVIGATION UPDATE ==========
    void UpdateNavigation()
    {
        if (currentStopIndex >= stops.Length) return;

        RouteStop targetStop = stops[currentStopIndex];
        if (targetStop.stopPoint == null) return;

        // Distance to next stop
        distanceToNextStop = Vector3.Distance(
            playerBus.transform.position,
            targetStop.stopPoint.position);

        // Update covered distance
        distanceCovered = totalRouteDistance - (distanceToNextStop / 1000f);

        // ETA calculation
        float speed = Mathf.Max(playerBus.speedKmh, 20f); // assume 20 km/h min in city
        etaMinutes = (distanceToNextStop / 1000f) / speed * 60f;

        // Check arrival
        if (distanceToNextStop < arrivalRadius)
        {
            ArriveAtCurrentStop();
        }

        // Update turn instruction
        if (showTurnByTurn && turnInstructions.Count > 0)
        {
            while (currentTurnIndex < turnInstructions.Count &&
                   Vector3.Distance(playerBus.transform.position, turnInstructions[currentTurnIndex].turnPoint) < 10f)
            {
                currentTurnIndex++;
            }
        }

        // Next stop alert
        if (announceNextStop && distanceToNextStop < nextStopAlertRadius && distanceToNextStop > arrivalRadius)
        {
            // One-time alert (track with flag in full game)
            if (Random.value < 0.01f) // debounce
                AnnounceNextStop(targetStop);
        }
    }

    void ArriveAtCurrentStop()
    {
        RouteStop stop = stops[currentStopIndex];
        OnArrivedAtStop?.Invoke(stop);

        // Trigger passenger system
        PassengerSystem.Instance?.ArriveAtStop(new BusStop
        {
            stopName = stop.stopName,
            stopPoint = stop.stopPoint
        });

        // Announce arrival
        Announce($"पहुँच गए! {stop.stopName} / Arrived at {stop.stopName}");

        // Check if terminal
        if (stop.isTerminal || currentStopIndex >= stops.Length - 1)
        {
            OnRouteCompleted?.Invoke();
            Announce("Route completed! रूट पूरा हुआ! 🎉");
            return;
        }

        // Move to next stop
        currentStopIndex++;
        OnNextStopChanged?.Invoke(stops[currentStopIndex]);
    }

    void AnnounceNextStop(RouteStop stop)
    {
        string hindi = GetHindiStopName(stop.stopName);
        string msg = $"अगला स्टॉप: {hindi} / Next stop: {stop.stopName}";
        OnNavigationAnnouncement?.Invoke(msg);
        BusUIController.Instance?.ShowNotification(msg);
        BusAudioController.Instance?.PlayConductorBell();
    }

    string GetHindiStopName(string english)
    {
        // Simple mapping - in full game, use localization table
        var map = new Dictionary<string, string>
        {
            {"Howrah Bridge", "हावड़ा पुल"},
            {"Salt Lake", "सॉल्ट लेक"},
            {"Park Street", "पार्क स्ट्रीट"},
            {"Esplanade", "एस्प्लेनेड"},
            {"Central Avenue", "सेंट्रल एवेन्यू"},
            {"Shyambazar", "श्यामबाजार"},
            {"Burrabazar", "बोरोबाज़ार"}
        };
        return map.ContainsKey(english) ? map[english] : english;
    }

    void Announce(string msg)
    {
        OnNavigationAnnouncement?.Invoke(msg);
    }

    // ========== UI UPDATE ==========
    void UpdateUI()
    {
        if (routeNameText != null) routeNameText.text = routeName;
        if (busNumber != null && nextStopText != null)
            nextStopText.text = currentStopIndex < stops.Length ?
                $"Next: {stops[currentStopIndex].stopName}" : "Route Complete";

        if (distanceText != null)
            distanceText.text = distanceToNextStop >= 1000 ?
                $"{(distanceToNextStop / 1000f):F1} km" :
                $"{Mathf.RoundToInt(distanceToNextStop)} m";

        if (etaText != null)
            etaText.text = $"{Mathf.RoundToInt(etaMinutes)} min";

        // Progress bar
        if (progressFill != null && totalRouteDistance > 0)
            progressFill.fillAmount = Mathf.Clamp01(distanceCovered / totalRouteDistance);

        // Turn instruction
        if (turnInstructionText != null && showTurnByTurn && currentTurnIndex < turnInstructions.Count)
        {
            TurnInstruction turn = turnInstructions[currentTurnIndex];
            string arrow = turn.type == TurnType.Left ? "⬅️" :
                          turn.type == TurnType.Right ? "➡️" :
                          turn.type == TurnType.Destination ? "🏁" : "⬆️";
            turnInstructionText.text = $"{arrow} {turn.type} in {Mathf.RoundToInt(turn.distance)}m";
        }

        // GPS Arrow
        if (gpsArrow != null && currentStopIndex < stops.Length && stops[currentStopIndex].stopPoint != null)
        {
            Vector3 dirToStop = stops[currentStopIndex].stopPoint.position - playerBus.transform.position;
            float angle = Mathf.Atan2(dirToStop.x, dirToStop.z) * Mathf.Rad2Deg
                        - playerBus.transform.eulerAngles.y;
            gpsArrow.localRotation = Quaternion.Euler(0, 0, -angle);
        }
    }

    // ========== MINIMAP ==========
    void UpdateMinimap()
    {
        if (minimapPlayerMarker == null || playerBus == null) return;

        // Rotate player marker with bus heading
        float busAngle = playerBus.transform.eulerAngles.y;
        minimapPlayerMarker.localRotation = Quaternion.Euler(0, 0, -busAngle);

        // Minimap camera follows bus
        if (minimapCameraComponent != null)
        {
            Vector3 camPos = playerBus.transform.position + Vector3.up * minimapSize;
            minimapCameraComponent.transform.position = camPos;
            minimapCameraComponent.transform.rotation = Quaternion.Euler(90, 0, 0);
        }
    }

    // ========== QUERIES ==========
    public float GetDistanceToNextStop() => distanceToNextStop;
    public float GetETA() => etaMinutes;
    public float GetRouteProgress() => totalRouteDistance > 0 ? distanceCovered / totalRouteDistance : 0;
    public string GetNextStopName() => currentStopIndex < stops.Length ? stops[currentStopIndex].stopName : "N/A";
    public int GetCurrentStopIndex() => currentStopIndex;
    public int GetTotalStops() => stops != null ? stops.Length : 0;
    public float GetTotalRouteDistance() => totalRouteDistance;
}

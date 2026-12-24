using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Passenger System
/// Real people boarding, finding seats, standing, fare collection, conductor
/// Supports real human character models with animations
/// </summary>
public class PassengerSystem : MonoBehaviour
{
    public static PassengerSystem Instance { get; private set; }

    [System.Serializable]
    public class Passenger
    {
        public int id;
        public string name;           // Indian names: Ramesh, Sunita, Amit...
        public GameObject model;      // Real human character
        public Transform seatPoint;   // assigned seat
        public bool isSeated;
        public bool isStanding;
        public bool wantsToAlight;    // pressed bell
        public float farePaid;
        public string destination;    // stop name
        public PassengerState state;
        public Animator animator;
        public float boardingTimer;
    }

    public enum PassengerState
    {
        WaitingAtStop,   // standing at bus stop
        Boarding,        // walking into bus
        Seated,          // sitting
        Standing,        // holding handle
        MovingToExit,    // walking to door
        Alighting,       // getting off
        Gone             // despawned
    }

    [Header("=== PASSENGER SETTINGS ===")]
    public int maxPassengers = 40;
    public float boardingSpeed = 1.2f;
    public float fareBase = 5f;       // ₹5 base fare
    public float farePerKm = 2f;      // ₹2 per km
    public bool conductorEnabled = true;

    [Header("=== CHARACTER MODELS (Real People) ===")]
    [Tooltip("Indian male passenger prefabs - office worker, student, elderly, lady, child")]
    public GameObject[] malePrefabs;
    public GameObject[] femalePrefabs;
    public GameObject[] elderlyPrefabs;
    public GameObject[] childPrefabs;
    public GameObject conductorPrefab; // conductor with ticket machine

    [Header("=== SEAT & STANDING POINTS ===")]
    public Transform[] seats;            // all seat transforms in bus
    public Transform[] standingPoints;   // grab handles / standing spots
    public Transform[] boardPoints;      // entrance queue
    public Transform[] alightPoints;     // exit points outside bus

    [Header("=== BUS STOP REFERENCES ===")]
    public BusStop[] busStops;           // all stops on route

    [Header("=== INDIAN NAMES ===")]
    public string[] maleNames = { "Ramesh", "Amit", "Suresh", "Vikram", "Arjun", "Deepak", "Rajesh", "Sunil", "Arun", "Manoj" };
    public string[] femaleNames = { "Sunita", "Priya", "Kavita", "Meena", "Anjali", "Pooja", "Suman", "Rekha", "Divya", "Neha" };
    public string[] elderlyNames = { "Sharma ji", "Gupta ji", "Iyer ji", "Patel ji", "Reddy ji" };

    // Runtime
    private List<Passenger> passengers = new List<Passenger>();
    private List<Passenger> boardingQueue = new List<Passenger>();
    private float totalFareCollected;
    private int nextId = 1;
    private bool busStopped = false;
    private BusController bus;
    private BusDoorController doors;

    // Events
    public System.Action<float> OnFareCollected;
    public System.Action<Passenger> OnPassengerBoarded;
    public System.Action<Passenger> OnPassengerAlighted;
    public System.Action<string> OnConductorAnnouncement;

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        bus = FindObjectOfType<BusController>();
        doors = FindObjectOfType<BusDoorController>();

        if (doors != null)
        {
            doors.OnDoorsOpened += OnDoorsOpened;
            doors.OnDoorsClosed += OnDoorsClosed;
        }

        // Spawn conductor
        SpawnConductor();
    }

    void Update()
    {
        // Check if bus is stopped
        if (bus != null)
            busStopped = bus.speedKmh < 2f;

        // Process boarding
        ProcessBoarding();
        ProcessAlighting();
        UpdatePassengerAnimations();
    }

    // ========== BUS STOP ARRIVAL ==========
    public void ArriveAtStop(BusStop stop)
    {
        if (bus == null || !busStopped) return;

        // Open doors
        doors?.OpenDoors();

        // Announce
        Announce($"अगला स्टॉप: {stop.stopName} / Next: {stop.stopName}");

        // Spawn waiting passengers at stop
        SpawnWaitingPassengers(stop);

        // Mark passengers who want to get off here
        foreach (var p in passengers)
        {
            if (p.destination == stop.stopName && p.state == PassengerState.Seated)
            {
                p.wantsToAlight = true;
                p.state = PassengerState.MovingToExit;
                // Play "bell" animation
                p.animator?.SetTrigger("StandUp");
            }
        }
    }

    void SpawnWaitingPassengers(BusStop stop)
    {
        int waiting = Random.Range(2, 8); // 2-7 passengers waiting
        for (int i = 0; i < waiting; i++)
        {
            if (passengers.Count >= maxPassengers) break;

            Passenger p = CreatePassenger();
            p.state = PassengerState.WaitingAtStop;

            // Position at bus stop
            Transform spawnPoint = boardPoints.Length > 0 ?
                boardPoints[Random.Range(0, boardPoints.Length)] : transform;
            p.model.transform.position = spawnPoint.position + Random.insideUnitSphere * 0.5f;

            // Assign random destination (next stops)
            if (stop.connectedStops != null && stop.connectedStops.Length > 0)
            {
                BusStop dest = stop.connectedStops[Random.Range(0, stop.connectedStops.Length)];
                p.destination = dest.stopName;
            }

            boardingQueue.Add(p);
        }
    }

    // ========== BOARDING ==========
    void ProcessBoarding()
    {
        if (boardingQueue.Count == 0 || !busStopped) return;
        if (doors == null || !doors.AreDoorsOpen()) return;

        // Board one passenger at a time
        Passenger p = boardingQueue[0];

        if (p.state == PassengerState.WaitingAtStop)
        {
            p.state = PassengerState.Boarding;
            p.animator?.SetTrigger("Walk");
        }

        if (p.state == PassengerState.Boarding)
        {
            // Walk to nearest seat or standing point
            Transform target = FindAvailableSeatOrStand(p);
            if (target != null)
            {
                p.model.transform.position = Vector3.MoveTowards(
                    p.model.transform.position,
                    target.position,
                    boardingSpeed * Time.deltaTime);

                // Face direction
                Vector3 dir = target.position - p.model.transform.position;
                if (dir.magnitude > 0.1f)
                {
                    Quaternion look = Quaternion.LookRotation(dir);
                    p.model.transform.rotation = Quaternion.Slerp(p.model.transform.rotation, look, Time.deltaTime * 5f);
                }

                // Arrived?
                if (Vector3.Distance(p.model.transform.position, target.position) < 0.3f)
                {
                    // Board!
                    if (doors.TryBoardPassenger(p.id))
                    {
                        p.seatPoint = target;
                        p.isSeated = target.CompareTag("Seat");
                        p.state = p.isSeated ? PassengerState.Seated : PassengerState.Standing;

                        if (p.isSeated)
                            p.animator?.SetTrigger("Sit");
                        else
                            p.animator?.SetTrigger("StandHold");

                        p.farePaid = CalculateFare(p.destination);
                        totalFareCollected += p.farePaid;
                        OnFareCollected?.Invoke(p.farePaid);
                        OnPassengerBoarded?.Invoke(p);

                        passengers.Add(p);
                        boardingQueue.Remove(p);

                        // Conductor collects fare
                        if (conductorEnabled)
                            StartCoroutine(ConductorCollectFare(p));
                    }
                }
            }
        }
    }

    Transform FindAvailableSeatOrStand(Passenger p)
    {
        // Prefer seats for elderly, children, ladies
        bool preferSeat = p.name.Contains("ji") || p.model.name.Contains("Child") || p.model.name.Contains("Female");

        if (preferSeat || Random.value > 0.4f)
        {
            foreach (Transform seat in seats)
            {
                if (seat != null && !IsSeatTaken(seat))
                    return seat;
            }
        }

        // Stand at handle
        foreach (Transform stand in standingPoints)
        {
            if (stand != null && !IsSeatTaken(stand))
                return stand;
        }

        return null;
    }

    bool IsSeatTaken(Transform point)
    {
        foreach (var p in passengers)
        {
            if (p.seatPoint == point) return true;
        }
        return false;
    }

    // ========== ALIGHTING ==========
    void ProcessAlighting()
    {
        if (!busStopped) return;
        if (doors == null || !doors.AreDoorsOpen()) return;

        foreach (Passenger p in passengers.ToArray())
        {
            if (p.state == PassengerState.MovingToExit && alightPoints.Length > 0)
            {
                Transform exit = alightPoints[0];
                p.model.transform.position = Vector3.MoveTowards(
                    p.model.transform.position,
                    exit.position,
                    boardingSpeed * 1.2f * Time.deltaTime);

                if (Vector3.Distance(p.model.transform.position, exit.position) < 0.3f)
                {
                    // Alighted!
                    doors.TryAlightPassenger(p.id);
                    p.state = PassengerState.Alighting;
                    OnPassengerAlighted?.Invoke(p);

                    // Despawn after delay
                    StartCoroutine(DespawnPassenger(p));
                }
            }
        }
    }

    IEnumerator DespawnPassenger(Passenger p)
    {
        yield return new WaitForSeconds(2f);
        p.state = PassengerState.Gone;
        passengers.Remove(p);
        if (p.model != null) Destroy(p.model);
    }

    // ========== FARE CALCULATION ==========
    float CalculateFare(string destination)
    {
        // Simple: base + per km (would use route distance in full game)
        float distance = Random.Range(2f, 12f); // km
        float fare = fareBase + (farePerKm * distance);

        // Round to nearest ₹5 (Indian ticket system)
        fare = Mathf.Ceil(fare / 5f) * 5f;

        return fare;
    }

    IEnumerator ConductorCollectFare(Passenger p)
    {
        yield return new WaitForSeconds(Random.Range(1f, 3f));

        // Conductor walks to passenger (in full game, animate conductor)
        // Ticket machine sound
        BusAudioController.Instance?.PlayTicket();

        // Announcement
        if (Random.value > 0.5f)
            Announce($"Ticket! Ticket! {p.destination} ka ticket ₹{p.farePaid}");
    }

    // ========== PASSENGER CREATION ==========
    Passenger CreatePassenger()
    {
        Passenger p = new Passenger();
        p.id = nextId++;

        // Random demographics
        int type = Random.Range(0, 10);
        GameObject prefab;
        string name;

        if (type < 4) // 40% male
        {
            prefab = malePrefabs[Random.Range(0, malePrefabs.Length)];
            name = maleNames[Random.Range(0, maleNames.Length)];
        }
        else if (type < 7) // 30% female
        {
            prefab = femalePrefabs[Random.Range(0, femalePrefabs.Length)];
            name = femaleNames[Random.Range(0, femaleNames.Length)];
        }
        else if (type < 9) // 20% elderly
        {
            prefab = elderlyPrefabs[Random.Range(0, elderlyPrefabs.Length)];
            name = elderlyNames[Random.Range(0, elderlyNames.Length)];
        }
        else // 10% child
        {
            prefab = childPrefabs[Random.Range(0, childPrefabs.Length)];
            name = "Child";
        }

        p.name = name;
        p.model = Instantiate(prefab);
        p.model.name = $"{name}_{p.id}";
        p.animator = p.model.GetComponent<Animator>();

        // Random slight scale variation for realism
        float scale = Random.Range(0.95f, 1.05f);
        p.model.transform.localScale = Vector3.one * scale;

        return p;
    }

    void SpawnConductor()
    {
        if (conductorPrefab == null || seats.Length < 1) return;

        GameObject c = Instantiate(conductorPrefab, seats[0].position, seats[0].rotation);
        c.name = "Conductor";
        // Conductor sits near door with ticket machine
    }

    // ========== ANIMATIONS ==========
    void UpdatePassengerAnimations()
    {
        foreach (var p in passengers)
        {
            if (p.animator == null) continue;

            // Idle fidgeting for standing passengers
            if (p.state == PassengerState.Standing && bus != null && bus.speedKmh > 10f)
            {
                // Slight sway with bus movement
                float sway = Mathf.Sin(Time.time * 2f + p.id) * 0.02f;
                p.model.transform.Rotate(0, 0, sway);
            }
        }
    }

    // ========== DOOR EVENTS ==========
    void OnDoorsOpened()
    {
        // Allow boarding/alighting
    }

    void OnDoorsClosed()
    {
        // Clear waiting queue if doors close
        foreach (var p in boardingQueue.ToArray())
        {
            if (p.state == PassengerState.WaitingAtStop || p.state == PassengerState.Boarding)
            {
                // Passenger missed the bus - despawn
                if (p.model != null) Destroy(p.model);
                boardingQueue.Remove(p);
            }
        }
    }

    // ========== ANNOUNCEMENTS ==========
    public void Announce(string message)
    {
        OnConductorAnnouncement?.Invoke(message);
        BusUIController.Instance?.ShowNotification(message);
        BusAudioController.Instance?.PlayConductorBell();
    }

    // ========== QUERIES ==========
    public int GetPassengerCount() => passengers.Count;
    public float GetTotalFare() => totalFareCollected;
    public int GetWaitingCount() => boardingQueue.Count;
    public int GetStandingCount()
    {
        int count = 0;
        foreach (var p in passengers)
            if (p.state == PassengerState.Standing) count++;
        return count;
    }
}

/// <summary>
/// Bus Stop data - place on each stop in scene
/// </summary>
[System.Serializable]
public class BusStop
{
    public string stopName;
    public Transform stopPoint;
    public BusStop[] connectedStops; // stops reachable from here
    public string[] routesServed;
    public bool hasShelter;
    public bool hasTimetable;
}

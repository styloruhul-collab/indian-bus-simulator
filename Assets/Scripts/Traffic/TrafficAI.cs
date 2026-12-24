using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// INDIAN BUS SIMULATOR - Traffic AI System
/// Real Indian traffic: Auto-rickshaws, bikes, cars, trucks, cycles, cows
/// Lane-following, traffic signals, honking, chaotic Indian driving
/// </summary>
public class TrafficAI : MonoBehaviour
{
    public static TrafficAI Instance { get; private set; }

    [System.Serializable]
    public class TrafficVehicle
    {
        public GameObject model;
        public VehicleType type;
        public Transform[] waypoints;    // path to follow
        public int currentWaypoint;
        public float speed;
        public float maxSpeed;
        public float acceleration;
        public float stoppingDistance;
        public bool isStopped;
        public bool honking;
        public bool atRedLight;
        public TrafficState state;
        public Renderer[] renderers;      // for color variation
    }

    public enum VehicleType
    {
        Car,           // hatchback, sedan
        AutoRickshaw,  // 3-wheeler - MOST COMMON
        Bike,          // motorcycle
        Truck,         // lorry
        CycleRickshaw, // pedal rickshaw
        ERickshaw,     // electric rickshaw
        Cow,           // sacred cow on road!
        Dog,           // street dog
        Pedestrian,    // person crossing
        Taxi,          // kaali-peeli
        Bus            // other buses
    }

    public enum TrafficState
    {
        Following,     // driving normally
        Stopping,      // slowing for obstacle
        Waiting,       // stopped at signal/queue
        Turning,       // turning at junction
        Rerouting,     // stuck - finding new path
        Parking,       // parked at side
        Crossing       // pedestrian crossing
    }

    [Header("=== TRAFFIC SETTINGS ===")]
    public int maxVehicles = 50;
    public float spawnRadius = 150f;
    public float despawnRadius = 200f;
    public float trafficDensity = 0.7f; // 0..1
    public bool enableCows = true;
    public bool enableChaoticDriving = true; // Indian-style lane cutting

    [Header("=== VEHICLE PREFABS (Real Indian Vehicles) ===")]
    public GameObject[] carPrefabs;
    public GameObject[] autoRickshawPrefabs;   // yellow-green, yellow-black
    public GameObject[] bikePrefabs;
    public GameObject[] truckPrefabs;
    public GameObject[] cycleRickshawPrefabs;
    public GameObject[] eRickshawPrefabs;
    public GameObject[] cowPrefabs;
    public GameObject[] dogPrefabs;
    public GameObject[] pedestrianPrefabs;     // real people
    public GameObject[] taxiPrefabs;
    public GameObject[] busPrefabs;            // other buses on road

    [Header("=== TRAFFIC LIGHTS ===")]
    public TrafficLight[] trafficLights;

    [Header("=== WAYPOINT NETWORK ===")]
    public Transform[] mainRoadWaypoints;      // main road path
    public Transform[] laneWaypointsLeft;
    public Transform[] laneWaypointsRight;

    [Header("=== PLAYER REFERENCE ===")]
    public BusController playerBus;

    // Runtime
    private List<TrafficVehicle> activeVehicles = new List<TrafficVehicle>();
    private float spawnTimer;
    private float despawnCheckTimer;

    // Events
    public System.Action<string> OnTrafficEvent; // "Auto cut you!", "Cow on road!"

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    void Start()
    {
        if (playerBus == null) playerBus = FindObjectOfType<BusController>();
        StartCoroutine(SpawnTraffic());
    }

    void Update()
    {
        UpdateAllVehicles();
        despawnCheckTimer += Time.deltaTime;
        if (despawnCheckTimer > 2f)
        {
            despawnCheckTimer = 0f;
            DespawnFarVehicles();
        }
    }

    // ========== SPAWNING ==========
    System.Collections.IEnumerator SpawnTraffic()
    {
        while (true)
        {
            if (activeVehicles.Count < maxVehicles * trafficDensity)
            {
                SpawnVehicle();
            }
            yield return new WaitForSeconds(Random.Range(1f, 3f));
        }
    }

    void SpawnVehicle()
    {
        if (playerBus == null) return;

        // Random position around player
        Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(80f, spawnRadius);
        Vector3 spawnPos = playerBus.transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);

        // Choose vehicle type (weighted - more autos and bikes like real India!)
        VehicleType type = ChooseVehicleType();

        GameObject prefab = GetPrefabForType(type);
        if (prefab == null) return;

        GameObject vehicle = Instantiate(prefab, spawnPos, Quaternion.identity);
        TrafficVehicle tv = new TrafficVehicle
        {
            model = vehicle,
            type = type,
            speed = 0f,
            maxSpeed = GetMaxSpeed(type),
            acceleration = GetAcceleration(type),
            stoppingDistance = GetStoppingDistance(type),
            state = TrafficState.Following,
            renderers = vehicle.GetComponentsInChildren<Renderer>()
        };

        // Assign waypoints (simple: follow road ahead of player)
        tv.waypoints = GetWaypointsNear(spawnPos);

        // Random color for cars
        if (type == VehicleType.Car || type == VehicleType.Taxi)
            RandomizeColor(tv);

        activeVehicles.Add(tv);
    }

    VehicleType ChooseVehicleType()
    {
        // Weighted random - reflect real Indian traffic mix
        float roll = Random.value;
        if (roll < 0.25f) return VehicleType.AutoRickshaw;  // 25%
        if (roll < 0.45f) return VehicleType.Bike;          // 20%
        if (roll < 0.65f) return VehicleType.Car;           // 20%
        if (roll < 0.75f) return VehicleType.Pedestrian;    // 10%
        if (roll < 0.82f) return VehicleType.Truck;         // 7%
        if (roll < 0.87f) return VehicleType.CycleRickshaw; // 5%
        if (roll < 0.91f) return VehicleType.Taxi;          // 4%
        if (roll < 0.95f) return VehicleType.ERickshaw;     // 4%
        if (roll < 0.98f && enableCows) return VehicleType.Cow; // 3%
        if (roll < 0.99f) return VehicleType.Dog;           // 1%
        return VehicleType.Bus;                             // 1%
    }

    GameObject GetPrefabForType(VehicleType type)
    {
        switch (type)
        {
            case VehicleType.Car: return Pick(carPrefabs);
            case VehicleType.AutoRickshaw: return Pick(autoRickshawPrefabs);
            case VehicleType.Bike: return Pick(bikePrefabs);
            case VehicleType.Truck: return Pick(truckPrefabs);
            case VehicleType.CycleRickshaw: return Pick(cycleRickshawPrefabs);
            case VehicleType.ERickshaw: return Pick(eRickshawPrefabs);
            case VehicleType.Cow: return Pick(cowPrefabs);
            case VehicleType.Dog: return Pick(dogPrefabs);
            case VehicleType.Pedestrian: return Pick(pedestrianPrefabs);
            case VehicleType.Taxi: return Pick(taxiPrefabs);
            case VehicleType.Bus: return Pick(busPrefabs);
            default: return null;
        }
    }

    GameObject Pick(GameObject[] arr)
    {
        if (arr == null || arr.Length == 0) return null;
        return arr[Random.Range(0, arr.Length)];
    }

    float GetMaxSpeed(VehicleType type)
    {
        switch (type)
        {
            case VehicleType.Car: return Random.Range(40f, 70f);
            case VehicleType.AutoRickshaw: return Random.Range(25f, 40f);
            case VehicleType.Bike: return Random.Range(35f, 60f);
            case VehicleType.Truck: return Random.Range(30f, 50f);
            case VehicleType.CycleRickshaw: return Random.Range(8f, 15f);
            case VehicleType.ERickshaw: return Random.Range(20f, 30f);
            case VehicleType.Cow: return Random.Range(3f, 8f);
            case VehicleType.Dog: return Random.Range(5f, 15f);
            case VehicleType.Pedestrian: return Random.Range(3f, 6f);
            case VehicleType.Taxi: return Random.Range(35f, 55f);
            case VehicleType.Bus: return Random.Range(30f, 50f);
            default: return 30f;
        }
    }

    float GetAcceleration(VehicleType type)
    {
        switch (type)
        {
            case VehicleType.Bike: return 8f;
            case VehicleType.Car: return 6f;
            case VehicleType.AutoRickshaw: return 4f;
            case VehicleType.Truck: return 2.5f;
            case VehicleType.Cow: return 1f;
            case VehicleType.Pedestrian: return 2f;
            default: return 4f;
        }
    }

    float GetStoppingDistance(VehicleType type)
    {
        switch (type)
        {
            case VehicleType.Truck: return 8f;
            case VehicleType.Bus: return 7f;
            case VehicleType.Car: return 5f;
            case VehicleType.AutoRickshaw: return 3f;
            case VehicleType.Bike: return 3f;
            case VehicleType.Cow: return 4f;
            default: return 4f;
        }
    }

    Transform[] GetWaypointsNear(Vector3 pos)
    {
        if (mainRoadWaypoints == null || mainRoadWaypoints.Length == 0) return null;

        // Find nearest waypoint and create a path
        int nearest = 0;
        float minDist = float.MaxValue;
        for (int i = 0; i < mainRoadWaypoints.Length; i++)
        {
            float d = Vector3.Distance(pos, mainRoadWaypoints[i].position);
            if (d < minDist) { minDist = d; nearest = i; }
        }

        // Return next 10 waypoints
        int pathLength = Mathf.Min(10, mainRoadWaypoints.Length - nearest);
        Transform[] path = new Transform[pathLength];
        for (int i = 0; i < pathLength; i++)
            path[i] = mainRoadWaypoints[nearest + i];

        return path;
    }

    // ========== VEHICLE UPDATE ==========
    void UpdateAllVehicles()
    {
        if (playerBus == null) return;

        foreach (var tv in activeVehicles.ToArray())
        {
            if (tv.model == null) continue;

            float distToPlayer = Vector3.Distance(tv.model.transform.position, playerBus.transform.position);

            // Distance-based LOD: update less when far
            if (distToPlayer > despawnRadius) continue;

            switch (tv.state)
            {
                case TrafficState.Following:
                    UpdateFollowing(tv, distToPlayer);
                    break;
                case TrafficState.Stopping:
                    UpdateStopping(tv);
                    break;
                case TrafficState.Waiting:
                    UpdateWaiting(tv);
                    break;
                case TrafficState.Crossing:
                    UpdateCrossing(tv);
                    break;
            }

            // Apply movement
            if (!tv.isStopped)
            {
                if (tv.waypoints != null && tv.currentWaypoint < tv.waypoints.Length)
                {
                    MoveTowardsWaypoint(tv);
                }
                else if (tv.type != VehicleType.Pedestrian && tv.type != VehicleType.Cow && tv.type != VehicleType.Dog)
                {
                    // Simple forward movement
                    tv.model.transform.Translate(Vector3.forward * tv.speed * Time.deltaTime);
                }
            }

            // Check traffic lights
            CheckTrafficLight(tv);

            // Check collision with player
            CheckPlayerCollision(tv, distToPlayer);

            // Indian chaotic driving: occasional lane cutting
            if (enableChaoticDriving && Random.value < 0.001f)
            {
                ChaoticManeuver(tv);
            }
        }
    }

    void UpdateFollowing(TrafficVehicle tv, float distToPlayer)
    {
        // Speed control
        float targetSpeed = tv.maxSpeed;

        // Slow down near player bus
        if (distToPlayer < 15f)
        {
            // Check if player is ahead
            Vector3 toPlayer = playerBus.transform.position - tv.model.transform.position;
            float dot = Vector3.Dot(tv.model.transform.forward, toPlayer.normalized);
            if (dot > 0.7f) // player is ahead
            {
                targetSpeed = Mathf.Min(targetSpeed, playerBus.speedKmh * 0.8f);
                if (distToPlayer < tv.stoppingDistance + 5f)
                {
                    tv.state = TrafficState.Stopping;
                    return;
                }
            }
        }

        // Check for vehicles ahead (simple raycast)
        if (Physics.Raycast(tv.model.transform.position + Vector3.up, tv.model.transform.forward,
            out RaycastHit hit, tv.stoppingDistance + 3f))
        {
            if (hit.collider.gameObject != tv.model)
            {
                tv.state = TrafficState.Stopping;
                return;
            }
        }

        // Accelerate
        tv.speed = Mathf.Lerp(tv.speed, targetSpeed, tv.acceleration * Time.deltaTime);
        tv.speed = Mathf.Clamp(tv.speed, 0f, tv.maxSpeed);
        tv.isStopped = false;
    }

    void UpdateStopping(TrafficVehicle tv)
    {
        tv.speed = Mathf.Lerp(tv.speed, 0f, 8f * Time.deltaTime);
        tv.isStopped = tv.speed < 1f;

        // Resume if clear
        if (tv.isStopped)
        {
            // Raycast ahead
            if (!Physics.Raycast(tv.model.transform.position + Vector3.up,
                tv.model.transform.forward, tv.stoppingDistance + 3f))
            {
                tv.state = TrafficState.Following;
            }
        }
    }

    void UpdateWaiting(TrafficVehicle tv)
    {
        // Wait at red light
        tv.speed = 0f;
        tv.isStopped = true;

        // Check if light turned green
        if (!tv.atRedLight)
        {
            tv.state = TrafficState.Following;
            tv.isStopped = false;
        }
    }

    void UpdateCrossing(TrafficVehicle tv)
    {
        // Pedestrian crossing road
        tv.speed = Mathf.Lerp(tv.speed, tv.maxSpeed, 3f * Time.deltaTime);

        // Cross to other side
        Vector3 target = tv.model.transform.position + tv.model.transform.right * 10f;
        tv.model.transform.position = Vector3.MoveTowards(
            tv.model.transform.position, target, tv.speed * Time.deltaTime);

        if (Vector3.Distance(tv.model.transform.position, target) < 0.5f)
        {
            // Crossed - despawn
            tv.state = TrafficState.Waiting;
            Destroy(tv.model);
            activeVehicles.Remove(tv);
        }
    }

    void MoveTowardsWaypoint(TrafficVehicle tv)
    {
        Transform wp = tv.waypoints[tv.currentWaypoint];
        if (wp == null) { tv.currentWaypoint++; return; }

        Vector3 target = wp.position;
        Vector3 direction = target - tv.model.transform.position;
        direction.y = 0;

        if (direction.magnitude < 3f)
        {
            tv.currentWaypoint++;
            return;
        }

        // Face movement direction
        Quaternion targetRot = Quaternion.LookRotation(direction);
        tv.model.transform.rotation = Quaternion.Slerp(
            tv.model.transform.rotation, targetRot, 3f * Time.deltaTime);

        // Move
        tv.model.transform.position += tv.model.transform.forward * tv.speed * Time.deltaTime;

        // Wheel rotation for cars/bikes
        RotateWheels(tv);
    }

    void RotateWheels(TrafficVehicle tv)
    {
        Transform[] wheels = tv.model.GetComponentsInChildren<Transform>();
        foreach (Transform w in wheels)
        {
            if (w.name.Contains("Wheel") || w.name.Contains("wheel"))
            {
                w.Rotate(Vector3.right, tv.speed * 10f * Time.deltaTime);
            }
        }
    }

    void CheckTrafficLight(TrafficVehicle tv)
    {
        if (trafficLights == null) return;

        foreach (var light in trafficLights)
        {
            if (light == null) continue;

            float dist = Vector3.Distance(tv.model.transform.position, light.transform.position);
            if (dist < 20f && light.IsRed())
            {
                // Check if approaching the light
                Vector3 toLight = light.transform.position - tv.model.transform.position;
                float dot = Vector3.Dot(tv.model.transform.forward, toLight.normalized);
                if (dot > 0.7f)
                {
                    tv.atRedLight = true;
                    tv.state = TrafficState.Waiting;
                    return;
                }
            }
        }
        tv.atRedLight = false;
    }

    void CheckPlayerCollision(TrafficVehicle tv, float dist)
    {
        if (dist > 8f) return;

        // Check if player is too close
        Vector3 toPlayer = playerBus.transform.position - tv.model.transform.position;
        float angle = Vector3.Angle(tv.model.transform.forward, toPlayer);

        if (dist < 5f && angle < 30f)
        {
            // Player is cutting off this vehicle - honk!
            if (!tv.honking && Random.value < 0.3f)
            {
                tv.honking = true;
                OnTrafficEvent?.Invoke($"{tv.type} honked at you! 📢");

                // Play honk sound (from vehicle position)
                PlayVehicleHonk(tv);

                StartCoroutine(ResetHonk(tv));
            }
        }
    }

    System.Collections.IEnumerator ResetHonk(TrafficVehicle tv)
    {
        yield return new WaitForSeconds(3f);
        tv.honking = false;
    }

    void PlayVehicleHonk(TrafficVehicle tv)
    {
        // Different honks for different vehicles
        // Auto: "pom-pom" | Bike: short beep | Truck: loud air horn
        // In full game: play AudioClip at tv.model.transform.position
    }

    void ChaoticManeuver(TrafficVehicle tv)
    {
        // Indian-style: sudden lane change, overtake from wrong side
        if (tv.type == VehicleType.Bike || tv.type == VehicleType.AutoRickshaw)
        {
            float side = Random.value > 0.5f ? 1f : -1f;
            tv.model.transform.Rotate(0, side * 15f, 0);
            tv.speed *= 1.3f; // speed up while cutting

            if (Random.value < 0.3f)
            {
                OnTrafficEvent?.Invoke($"{tv.type} cut you off! 😤");
            }
        }
    }

    void RandomizeColor(TrafficVehicle tv)
    {
        if (tv.renderers == null) return;
        Color[] colors = { Color.white, Color.black, new Color(0.8f, 0.1f, 0.1f),
                          new Color(0.1f, 0.2f, 0.7f), new Color(0.9f, 0.9f, 0.8f),
                          new Color(0.9f, 0.75f, 0.1f) }; // yellow taxi
        Color c = colors[Random.Range(0, colors.Length)];
        foreach (var r in tv.renderers)
        {
            if (r != null && r.material != null)
                r.material.color = c;
        }
    }

    void DespawnFarVehicles()
    {
        foreach (var tv in activeVehicles.ToArray())
        {
            if (tv.model == null) { activeVehicles.Remove(tv); continue; }

            float dist = Vector3.Distance(tv.model.transform.position, playerBus.transform.position);
            if (dist > despawnRadius)
            {
                Destroy(tv.model);
                activeVehicles.Remove(tv);
            }
        }
    }

    // ========== QUERIES ==========
    public int GetVehicleCount() => activeVehicles.Count;
    public int GetVehicleCountByType(VehicleType type)
    {
        int count = 0;
        foreach (var tv in activeVehicles)
            if (tv.type == type) count++;
        return count;
    }
}

/// <summary>
/// Traffic Light component - attach to traffic signal GameObject
/// </summary>
public class TrafficLight : MonoBehaviour
{
    public enum LightState { Red, Yellow, Green }
    public LightState currentState = LightState.Green;
    public float greenDuration = 10f;
    public float yellowDuration = 3f;
    public float redDuration = 12f;

    public Light redLight;
    public Light yellowLight;
    public Light greenLight;

    private float timer;
    private float stateDuration;

    void Start()
    {
        stateDuration = greenDuration;
        UpdateVisuals();
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= stateDuration)
        {
            timer = 0f;
            switch (currentState)
            {
                case LightState.Green:
                    currentState = LightState.Yellow;
                    stateDuration = yellowDuration;
                    break;
                case LightState.Yellow:
                    currentState = LightState.Red;
                    stateDuration = redDuration;
                    break;
                case LightState.Red:
                    currentState = LightState.Green;
                    stateDuration = greenDuration;
                    break;
            }
            UpdateVisuals();
        }
    }

    void UpdateVisuals()
    {
        if (redLight) redLight.enabled = currentState == LightState.Red;
        if (yellowLight) yellowLight.enabled = currentState == LightState.Yellow;
        if (greenLight) greenLight.enabled = currentState == LightState.Green;
    }

    public bool IsRed() => currentState == LightState.Red;
    public bool IsYellow() => currentState == LightState.Yellow;
    public bool IsGreen() => currentState == LightState.Green;
}

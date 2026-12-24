using UnityEngine;
using System.Collections;

/// <summary>
/// INDIAN BUS SIMULATOR - Door Controller
/// Front door for passengers, rear exit door
/// Passenger boarding/alighting animation triggers
/// </summary>
public class BusDoorController : MonoBehaviour
{
    public static BusDoorController Instance { get; private set; }

    [Header("=== DOOR REFERENCES ===")]
    public Animator frontDoorAnimator;   // F_Door, B_Door params
    public Animator rearDoorAnimator;
    public Transform frontDoorPivot;
    public Transform rearDoorPivot;

    [Header("=== DOOR SETTINGS ===")]
    public float doorOpenAngle = 85f;
    public float doorSpeed = 2f;
    public bool frontDoorOpen = false;
    public bool rearDoorOpen = false;

    [Header("=== PASSENGER SPAWN POINTS ===")]
    public Transform[] passengerBoardPoints;    // where passengers stand to board
    public Transform[] passengerAlightPoints;   // where passengers exit to
    public Transform[] seatPoints;              // available seats inside bus

    [Header("=== EVENTS ===")]
    public System.Action OnDoorsOpened;
    public System.Action OnDoorsClosed;
    public System.Action<int> OnPassengerBoarded;   // seat index
    public System.Action<int> OnPassengerAlighted;  // passenger id

    private bool passengersCanBoard = false;
    private int currentPassengerCount = 0;
    private int maxPassengerCapacity = 40; // typical city bus

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void OpenDoors()
    {
        if (frontDoorOpen && rearDoorOpen) return;

        // Bus must be stopped to open doors
        var bus = GetComponentInParent<BusController>();
        if (bus != null && bus.speedKmh > 3f)
        {
            Debug.LogWarning("Bus must be stopped to open doors!");
            return;
        }

        frontDoorOpen = true;
        rearDoorOpen = true;
        passengersCanBoard = true;

        StartCoroutine(AnimateDoor(frontDoorPivot, doorOpenAngle));
        StartCoroutine(AnimateDoor(rearDoorPivot, doorOpenAngle));

        if (BusAudioController.Instance != null)
            BusAudioController.Instance.PlayDoorOpen();

        OnDoorsOpened?.Invoke();
    }

    public void CloseDoors()
    {
        if (!frontDoorOpen && !rearDoorOpen) return;

        frontDoorOpen = false;
        rearDoorOpen = false;
        passengersCanBoard = false;

        StartCoroutine(AnimateDoor(frontDoorPivot, 0f));
        StartCoroutine(AnimateDoor(rearDoorPivot, 0f));

        if (BusAudioController.Instance != null)
            BusAudioController.Instance.PlayDoorClose();

        OnDoorsClosed?.Invoke();
    }

    public void ToggleDoors()
    {
        if (frontDoorOpen) CloseDoors();
        else OpenDoors();
    }

    IEnumerator AnimateDoor(Transform pivot, float targetAngle)
    {
        if (pivot == null) yield break;

        Quaternion start = pivot.localRotation;
        Quaternion target = Quaternion.Euler(0, targetAngle, 0);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * doorSpeed;
            pivot.localRotation = Quaternion.Lerp(start, target, t);
            yield return null;
        }

        pivot.localRotation = target;
    }

    /// <summary>Called by PassengerSystem when a passenger boards</summary>
    public bool TryBoardPassenger(int passengerId)
    {
        if (!passengersCanBoard) return false;
        if (currentPassengerCount >= maxPassengerCapacity) return false;

        currentPassengerCount++;
        OnPassengerBoarded?.Invoke(currentPassengerCount);

        if (BusAudioController.Instance != null)
            BusAudioController.Instance.PlayTicket();

        return true;
    }

    /// <summary>Called by PassengerSystem when a passenger exits</summary>
    public bool TryAlightPassenger(int passengerId)
    {
        if (currentPassengerCount <= 0) return false;

        currentPassengerCount--;
        OnPassengerAlighted?.Invoke(passengerId);

        return true;
    }

    public int GetPassengerCount() => currentPassengerCount;
    public int GetMaxCapacity() => maxPassengerCapacity;
    public float GetLoadPercent() => (float)currentPassengerCount / maxPassengerCapacity;
    public bool AreDoorsOpen() => frontDoorOpen || rearDoorOpen;
}

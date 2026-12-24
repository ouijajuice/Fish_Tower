using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// this script handles the fishing mechanics for a player character.
/// it manages the fishing states, throwing the bobber, waiting for a fish to bite, and revealing the caught fish.
/// </summary>

public class FishingController : MonoBehaviour
{
    private enum FishingState
    {
        Idle,
        InFlight,
        Waiting,
        FishReady
    }

    [Header("Scene References")]
    public Camera playerCamera;
    public Transform rodTip;
    public Bobber bobber;
    public Transform fishSpawnPoint;

    [Header("Prefabs")]
    public GameObject fishPrefab;

    [Header("Throwing Settings")]
    [Tooltip("Forward speed of the bobber when cast.")]
    public float throwForce = 14f;
    [Tooltip("Extra upward lift to give the cast a nice arc.")]
    public float upwardLift = 3.5f;
    [Tooltip("Safety timeout in case the bobber is thrown off the map.")]
    public float maxFlightTime = 5f;

    [Header("Fishing Settings")]
    public float waitTime = 3.0f;
    public float biteDipDepth = 0.25f;

    private FishingState currentState = FishingState.Idle;
    private GameObject currentSpawnedFish;
    private Coroutine activeRoutine;

    private void OnEnable()
    {
        if (bobber != null)
        {
            bobber.OnHitWater += HandleHitWater;
            bobber.OnHitInvalidSurface += HandleMissedCast;
        }
    }

    private void OnDisable()
    {
        if (bobber != null)
        {
            bobber.OnHitWater -= HandleHitWater;
            bobber.OnHitInvalidSurface -= HandleMissedCast;
        }
    }

    private void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        ResetBobberToRod();
    }

    private void LateUpdate()
    {
        if (currentState == FishingState.Idle && rodTip != null && bobber != null)
        {
            bobber.transform.position = rodTip.position + Vector3.down * 0.5f;
        }
    }

    private void Update()
    {
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            HandleLeftClick();
        }
    }

    private void HandleLeftClick()
    {
        switch (currentState)
        {
            case FishingState.Idle:
                if (currentSpawnedFish != null)
                {
                    Destroy(currentSpawnedFish);
                }
                ThrowBobber();
                break;

            case FishingState.FishReady:
                RevealFish();
                break;

            // optional
            case FishingState.Waiting:
            case FishingState.InFlight:
                break;
        }
    }

    private void ThrowBobber()
    {
        currentState = FishingState.InFlight;

        Vector3 throwVelocity = (playerCamera.transform.forward * throwForce) + (Vector3.up * upwardLift);
        bobber.Launch(rodTip.position, throwVelocity);

        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(FlightTimeoutRoutine());
    }

    private void HandleHitWater()
    {
        if (currentState != FishingState.InFlight) return;

        if (activeRoutine != null) StopCoroutine(activeRoutine);
        activeRoutine = StartCoroutine(WaitForFishRoutine());
    }

    private void HandleMissedCast()
    {
        if (currentState != FishingState.InFlight) return;

        Debug.Log("Missed the water! Returning bobber to rod.");
        ResetBobberToRod();
    }

    private IEnumerator FlightTimeoutRoutine()
    {
        yield return new WaitForSeconds(maxFlightTime);
        if (currentState == FishingState.InFlight)
        {
            ResetBobberToRod();
        }
    }

    private IEnumerator WaitForFishRoutine()
    {
        currentState = FishingState.Waiting;
        Vector3 waterSurfacePos = bobber.transform.position;

        yield return new WaitForSeconds(waitTime);

        currentState = FishingState.FishReady;
        bobber.transform.position = waterSurfacePos + Vector3.down * biteDipDepth;
        Debug.Log("Fish on the line! Left-click to reel in.");
    }

    private void RevealFish()
    {
        if (fishPrefab != null && fishSpawnPoint != null)
        {
            currentSpawnedFish = Instantiate(fishPrefab, fishSpawnPoint.position, fishSpawnPoint.rotation, fishSpawnPoint);
        }

        ResetBobberToRod();
    }

    private void ResetBobberToRod()
    {
        if (activeRoutine != null)
        {
            StopCoroutine(activeRoutine);
            activeRoutine = null;
        }

        currentState = FishingState.Idle;
        if (bobber != null)
        {
            bobber.FreezePhysics();
            if (rodTip != null)
            {
                bobber.transform.position = rodTip.position + Vector3.down * 0.5f;
            }
        }
    }
}
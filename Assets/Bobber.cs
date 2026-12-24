using System;
using UnityEngine;

/// <summary>
/// this script handles a fishing bobber's physics and collision detection.
/// it allows the bobber to be launched, detects when it hits water or an invalid surface, and triggers events accordingly.
/// it works with both collision and trigger events.
/// </summary>

[RequireComponent(typeof(Rigidbody), typeof(Collider))]
public class Bobber : MonoBehaviour
{
    public event Action OnHitWater;
    public event Action OnHitInvalidSurface;

    private Rigidbody rb;
    private bool isCast = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        FreezePhysics();
    }

    public void Launch(Vector3 startPosition, Vector3 launchVelocity)
    {
        transform.position = startPosition;
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = launchVelocity;
        rb.angularVelocity = Vector3.zero;
        isCast = true;
    }

    public void FreezePhysics()
    {
        isCast = false;

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.useGravity = false;
        rb.isKinematic = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isCast) return;
        EvaluateHit(collision.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isCast) return;
        EvaluateHit(other.gameObject);
    }

    private void EvaluateHit(GameObject hitObject)
    {
        if (hitObject.CompareTag("Water"))
        {
            FreezePhysics();
            OnHitWater?.Invoke();
        }
        else if (!hitObject.CompareTag("Player"))
        {
            FreezePhysics();
            OnHitInvalidSurface?.Invoke();
        }
    }
}
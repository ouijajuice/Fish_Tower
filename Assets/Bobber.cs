using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(Collider), typeof(ConfigurableJoint))]
public class Bobber : MonoBehaviour
{
    public event Action OnHitWater;
    public event Action OnHitInvalidSurface;

    [Header("Hanging / Sway Settings")]
    public float hangLength = 0.5f;
    [Tooltip("Air resistance while hanging so it doesn't swing forever.")]
    public float hangDamping = 0.8f;

    private Rigidbody rb;
    private ConfigurableJoint joint;
    private bool isCast = false;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;

        rb = GetComponent<Rigidbody>();
        joint = GetComponent<ConfigurableJoint>();

        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        // freeze rotation to keep bobber upright
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // configure joint anchors and hard limit (spring = 0 means non-stretchy)
        joint.autoConfigureConnectedAnchor = false;
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = Vector3.zero;
        joint.linearLimitSpring = new SoftJointLimitSpring { spring = 0f, damper = 0f };
    }

    public void AttachToRod(Transform rodTip)
    {
        isCast = false;

        if (joint.connectedBody == null)
        {
            joint.connectedBody = rodTip.GetComponent<Rigidbody>();
        }

        // snap near the rod tip so it doesn't jerk from across the map
        transform.position = rodTip.position + Vector3.down * hangLength;
        transform.rotation = Quaternion.identity;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearDamping = hangDamping;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // apply hard distance limit like a taut fishing line
        joint.linearLimit = new SoftJointLimit
        {
            limit = hangLength,
            bounciness = 0f,
            contactDistance = 0f
        };

        SetJointMotion(ConfigurableJointMotion.Limited);
    }

    public void Launch(Vector3 startPosition, Vector3 launchVelocity)
    {
        // release the joint so the bobber flies freely
        SetJointMotion(ConfigurableJointMotion.Free);

        transform.position = startPosition;
        transform.rotation = Quaternion.identity;

        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearDamping = 0f;
        rb.linearVelocity = launchVelocity;
        rb.angularVelocity = Vector3.zero;
        isCast = true;
    }

    public void FreezePhysics()
    {
        isCast = false;
        SetJointMotion(ConfigurableJointMotion.Free);

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.useGravity = false;
        rb.isKinematic = true;
    }

    private void SetJointMotion(ConfigurableJointMotion motion)
    {
        joint.xMotion = motion;
        joint.yMotion = motion;
        joint.zMotion = motion;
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
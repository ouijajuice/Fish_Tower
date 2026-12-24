using UnityEngine;

public class LookAtTarget : MonoBehaviour
{
    [SerializeField] private Transform target;

    [Header("Allowed Axes")]
    [SerializeField] private bool rotateX = true;
    [SerializeField] private bool rotateY = true;
    [SerializeField] private bool rotateZ = true;

    private Vector3 offset;

    private void Start()
    {
        offset = transform.rotation.eulerAngles;
    }

    void Update()
    {
        if (target == null) return;

        Vector3 direction = target.position - transform.position;
        if (direction.sqrMagnitude < 0.0001f) return;

        Vector3 currentEuler = transform.eulerAngles;
        Vector3 targetEuler = Quaternion.LookRotation(direction).eulerAngles + offset;

        transform.eulerAngles = new Vector3(
            rotateX ? targetEuler.x : currentEuler.x,
            rotateY ? targetEuler.y : currentEuler.y,
            rotateZ ? targetEuler.z : currentEuler.z
        );
    }
}
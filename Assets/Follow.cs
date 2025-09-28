using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Positioning")]
    public Vector3 offset = new Vector3(0, 10f, -6f);
    public float smoothTime = 0.2f; // smaller = snappier, larger = floatier

    [Header("Rotation")]
    public Vector3 lookOffset = new Vector3(0, 1f, 0);
    public float rotationSmoothTime = 0.15f;

    private Vector3 velocity = Vector3.zero;
    private Quaternion rotationVelocity;

    void LateUpdate()
    {
        if (!target) return;

        // --- Smooth position ---
        Vector3 desiredPosition = target.position + offset;
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);

        // --- Smooth rotation ---
        Vector3 lookPoint = target.position + lookOffset;
        Quaternion targetRotation = Quaternion.LookRotation(lookPoint - transform.position);

        // Use Slerp for smooth spherical interpolation
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime / rotationSmoothTime);
    }
}

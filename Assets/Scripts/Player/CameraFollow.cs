using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;          // The player to follow
    public float smoothSpeed = 0.125f; // Smaller = slower/smoother
    public Vector3 offset;            // Optional offset from player

    void LateUpdate()
    {
        if (target == null) return;

        // Desired position = player position + offset
        Vector3 desiredPosition = target.position + offset;

        // Smoothly interpolate from current camera position to desired
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

        // Set camera position
        transform.position = smoothedPosition;
    }
}

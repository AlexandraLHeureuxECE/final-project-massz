using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to the player's Transform
    public Vector3 offset = new Vector3(0f, 2f, -5f); // Adjust camera position relative to the player
    public float smoothSpeed = 5f; // Speed of camera movement

    void LateUpdate()
    {
        if (player == null)
            return;

        // Rotate the offset based on the player's current rotation
        Vector3 rotatedOffset = player.rotation * offset;

        // Calculate the new camera position
        Vector3 desiredPosition = player.position + rotatedOffset;

        // Smoothly move the camera
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Make the camera look at the player
        transform.LookAt(player.position + Vector3.up * 1.5f); // Look slightly above center (optional)
    }

}
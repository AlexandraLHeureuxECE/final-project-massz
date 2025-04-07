using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player; // Reference to the player's Transform
    public Vector3 offset = new Vector3(0f, 2f, -5f); // Adjust camera position relative to the player
    public float smoothSpeed = 5f; // Speed of camera movement

    void LateUpdate()
    {
        if (player == null)
            return; // Avoid errors if player is not assigned

        // Desired camera position
        Vector3 desiredPosition = player.position + offset;

        // Smoothly move the camera to the desired position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);

        // Keep the camera looking at the player
        transform.LookAt(player);
    }
}
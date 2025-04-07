using UnityEngine;

public class TeleportToWinter : MonoBehaviour
{
    public Transform player;                // Your KnightCharacter
    public Transform winterSpawnPoint;      // Empty GameObject above WinterGround

    private bool hasTeleported = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!hasTeleported && other.CompareTag("Player"))
        {
            // Prevent repeated triggering
            hasTeleported = true;

            // Teleport
            player.position = winterSpawnPoint.position;

            // Stop any movement
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.MovePosition(winterSpawnPoint.position); // Ensures position sticks
            }

            Debug.Log("✅ Player teleported to winter biome.");
        }
    }
}

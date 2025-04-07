using UnityEngine;

public class TeleportToWinter : MonoBehaviour
{
    public Transform player; // Assign manually in Inspector
    public Transform winterSpawnPoint; // Assign manually in Inspector

    private void OnTriggerEnter(Collider other)
    {
        // Make sure only the player triggers teleport
        if (other.transform == player)
        {
            // Teleport the player to the winter spawn point
            player.position = winterSpawnPoint.position;

            // Optional: Zero out any existing velocity (if using Rigidbody)
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
            }

            Debug.Log("Player teleported to winter biome.");
        }
    }
}

using UnityEngine;

public class DrownAndRespawn : MonoBehaviour
{
    public Transform respawnPoint; // Assign in inspector

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
        {
            Respawn();
        }
    }

    void Respawn()
    {
        // Reset position
        transform.position = respawnPoint.position;
        // Optional: reset velocity if using Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity= Vector3.zero;
        }
    }
}
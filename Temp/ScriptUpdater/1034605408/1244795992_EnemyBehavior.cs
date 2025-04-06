using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public GameObject player;
    public Transform spawnPoint; // Assign the PlayerSpawnPoint here
    public GameObject jumpTrigger; // Assign the JumpTrigger here

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.gameObject == player)
            {
                // Determine if it was the JumpTrigger
                if (IsStomped(other))
                {
                    Debug.Log("Enemy defeated by jump!");
                    Destroy(gameObject); // or play death animation
                }
                else
                {
                    Debug.Log("Player hit enemy from side or below. Resetting...");
                    ResetPlayer();
                }
            }
        }
    }

    private bool IsStomped(Collider playerCollider)
    {
        // Check if the collider hit was the JumpTrigger
        return playerCollider.bounds.center.y > jumpTrigger.GetComponent<Collider>().bounds.center.y;
    }

    private void ResetPlayer()
    {
        player.transform.position = spawnPoint.position;
        Rigidbody rb = player.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero; // stop momentum
        }
    }
}
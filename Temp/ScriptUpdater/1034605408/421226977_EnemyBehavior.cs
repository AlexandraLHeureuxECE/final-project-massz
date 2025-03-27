using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public GameObject player;
    public Transform spawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player hit the enemy from the side or bottom. Resetting...");
            ResetPlayer();
        }
    }

    private void ResetPlayer()
    {
        if (player != null && spawnPoint != null)
        {
            player.transform.position = spawnPoint.position;

            // Optional: stop momentum
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
            }
        }
    }
}

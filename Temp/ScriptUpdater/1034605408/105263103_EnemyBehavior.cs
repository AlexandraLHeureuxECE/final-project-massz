using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    public GameObject player;
    public Transform spawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player hit side or bottom — resetting...");
            ResetPlayer();
        }
    }

    private void ResetPlayer()
    {
        if (player != null && spawnPoint != null)
        {
            player.transform.position = spawnPoint.position;

            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
            }
        }
    }
}
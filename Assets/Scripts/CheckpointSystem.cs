using UnityEngine;

public class CheckpointSystem : MonoBehaviour
{
    private Vector3 lastCheckpointPosition;
    private bool hasReachedCheckpoint = false;

    void Start()
    {
        // Set initial spawn point as first checkpoint
        lastCheckpointPosition = transform.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Checkpoint"))
        {
            // Update the last checkpoint position
            lastCheckpointPosition = other.transform.position;
            hasReachedCheckpoint = true;
            Debug.Log("Checkpoint reached!");
        }
    }

    public void RespawnAtCheckpoint()
    {
        if (hasReachedCheckpoint)
        {
            // Respawn the player at the last checkpoint
            transform.position = lastCheckpointPosition;
            Debug.Log("Respawning at checkpoint");
        }
    }
}
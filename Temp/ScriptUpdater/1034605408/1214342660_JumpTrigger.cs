using UnityEngine;

public class JumpTrigger : MonoBehaviour
{
    public GameObject enemyToDestroy;
    public float bounceForce = 10f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Enemy stomped!");

            // Bounce the player upward
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, bounceForce, rb.linearVelocity.z);
            }

            // Destroy the enemy
            Destroy(enemyToDestroy);
        }
    }
}
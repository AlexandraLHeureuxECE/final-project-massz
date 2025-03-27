using UnityEngine;

public class JumpTrigger : MonoBehaviour
{
    public GameObject enemyToDestroy;
    public float bounceForce = 10f;
    public float destroyDelay = 0.1f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Bounce the player
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, bounceForce, rb.linearVelocity.z);
            }

            // Delay destroy to allow physics to resolve first
            Destroy(enemyToDestroy, destroyDelay);
        }
    }
}

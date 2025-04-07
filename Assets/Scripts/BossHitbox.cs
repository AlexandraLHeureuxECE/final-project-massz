using UnityEngine;

public class BossHitbox : MonoBehaviour
{
    public int damageAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth player = other.GetComponent<PlayerHealth>();
            if (player != null)
            {
                player.TakeDamage(damageAmount);
                Debug.Log("Boss hit the player for " + damageAmount + " damage!");
            }
        }
    }
}
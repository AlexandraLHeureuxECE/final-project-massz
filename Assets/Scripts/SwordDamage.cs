using UnityEngine;

public class SwordDamage : MonoBehaviour
{
    public int damageAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Sword touched: " + other.name);

        if (other.CompareTag("Boss"))
        {
            Debug.Log("Sword hit Abyssus!");
            BossHealth boss = other.GetComponent<BossHealth>();
            if (boss != null)
            {
                Debug.Log("BossHealth script found, dealing damage...");
                boss.TakeDamage(damageAmount);
            }
            else
            {
                Debug.LogWarning("BossHealth script not found on: " + other.name);
            }
        }
    }

}
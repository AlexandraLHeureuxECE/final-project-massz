using UnityEngine;

public class EnemyCollision : MonoBehaviour
{
    public int rewardCoins = 3;

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        Debug.Log("Player hit: " + hit.gameObject.name);

        if (hit.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Enemy hit! Gaining coins.");
            ProgressionManager.instance.AddCoins(rewardCoins);
            Destroy(hit.gameObject);
        }
    }
}
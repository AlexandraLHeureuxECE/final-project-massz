using UnityEngine;

public class CollectableCoin : MonoBehaviour
{
    public int coinValue = 1;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Coin collected!");
            ProgressionManager.instance.AddCoins(coinValue);
            Destroy(gameObject);
        }
    }
}

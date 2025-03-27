using UnityEngine;

public class CoinTest : MonoBehaviour
{
    void Start()
    {
        ProgressionManager.instance.AddCoins(5);
    }
}

// USED FOR testing the coin counter
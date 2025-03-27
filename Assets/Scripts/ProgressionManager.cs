using System;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

public class ProgressionManager : MonoBehaviour
{
    public static ProgressionManager instance;
    public int coins = 0;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;   
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void AddCoins(int amnt)
    {
        coins += amnt;
        Debug.Log(coins + " Coins added");
    }
}

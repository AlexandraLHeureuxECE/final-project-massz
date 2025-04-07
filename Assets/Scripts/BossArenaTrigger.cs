using UnityEngine;

public class BossArenaTrigger : MonoBehaviour
{
    public GameObject bossObject;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            bossObject.SetActive(true); // if boss was inactive
            bossObject.GetComponent<AbyssusAI>().Activate(); // start AI
            Destroy(gameObject); // remove trigger after entry
        }
    }
}
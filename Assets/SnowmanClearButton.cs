using UnityEngine;

public class SnowmanClearButton : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameObject[] snowmen = GameObject.FindGameObjectsWithTag("Snowman");
            foreach (GameObject snowman in snowmen)
            {
                Destroy(snowman);
            }

            Debug.Log("All snowmen defeated!");
        }
    }
}

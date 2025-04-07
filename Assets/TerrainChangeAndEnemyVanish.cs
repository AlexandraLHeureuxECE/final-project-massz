using UnityEngine;

public class TerrainChangeAndEnemyVanish : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public Material whiteMaterial;       // Drag your white terrain material here
    public GameObject holePrefab;        // Drag your PitHole prefab here

    private Terrain terrain;
    private bool playerInRange = false;

    void Start()
    {
        // Find the terrain once at the start
        terrain = GameObject.FindObjectOfType<Terrain>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    void Update()
    {
        if (playerInRange && Input.GetMouseButtonDown(0))
        {
            // 1. Change terrain material to white
            if (terrain != null && whiteMaterial != null)
            {
                terrain.materialTemplate = whiteMaterial;
            }

            // 2. Spawn the hole at the zombie's position, lowered slightly to fit terrain
            if (holePrefab != null)
            {
                Vector3 spawnPosition = transform.position;
                spawnPosition.y -= 2f; // Lower the hole so it appears embedded in terrain
                Instantiate(holePrefab, spawnPosition, Quaternion.identity);
            }

            // 3. Destroy the zombie (this GameObject)
            Destroy(gameObject);
        }
    }
}

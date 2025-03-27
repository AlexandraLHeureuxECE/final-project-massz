using UnityEngine;

using UnityEngine;

public class SwordPickup1 : MonoBehaviour
{
    public bool canPickup = false;
    public GameObject currentSword;
    public Transform weaponSlot;

    void Start()
    {
        // Find WeaponSlot child
        weaponSlot = transform.Find("WeaponSlot");
    }

    void Update()
    {
        // Press E to pickup
        if (canPickup && Input.GetKeyDown(KeyCode.E))
        {
            PickupSword();
        }
    }

    void PickupSword()
    {
        if (currentSword != null)
        {
            Transform handSlot = transform.Find("HandSlot");
            
            currentSword.GetComponent<Renderer>().enabled = true;
            currentSword.transform.SetParent(handSlot);
            
            currentSword.transform.localPosition = new Vector3(0.3f, 0, 0.2f);
    
            // Try different rotation combinations
            currentSword.transform.localRotation = Quaternion.Euler(
                -90,    // X-axis
                90,    // Y-axis
                0     // Z-axis
            );
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if collided object is a sword
        if (other.CompareTag("Sword"))
        {
            canPickup = true;
            currentSword = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Reset pickup state when leaving sword area
        if (other.CompareTag("Sword"))
        {
            canPickup = false;
            currentSword = null;
        }
    }
}
using UnityEngine;

public class SwordPickup : MonoBehaviour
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
            // Disable sword's world rendering
            currentSword.GetComponent<Renderer>().enabled = false;
            
            // Parent sword to weapon slot
            currentSword.transform.SetParent(weaponSlot);
            
            // Reset local position/rotation
            currentSword.transform.localPosition = Vector3.zero;
            currentSword.transform.localRotation = Quaternion.identity;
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

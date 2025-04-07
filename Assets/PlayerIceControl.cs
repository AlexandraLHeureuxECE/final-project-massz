using UnityEngine;

public class PlayerIceControl : MonoBehaviour
{
    private Rigidbody rb;
    private bool isOnIce = false;
    public float normalDrag = 5f;
    public float iceDrag = 0.5f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearDamping = normalDrag; // Set default
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ice"))
        {
            isOnIce = true;
            rb.linearDamping = iceDrag;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Ice"))
        {
            isOnIce = false;
            rb.linearDamping = normalDrag;
        }
    }
}
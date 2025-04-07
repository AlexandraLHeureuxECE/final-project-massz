using System.Collections;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public Collider swordCollider;

    void Start()
    {
        if (swordCollider != null)
            swordCollider.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(EnableSwordCollider());
        }
    }

    IEnumerator EnableSwordCollider()
    {
        swordCollider.enabled = true;
        yield return new WaitForSeconds(0.3f); // short window where sword deals damage
        swordCollider.enabled = false;
    }
}
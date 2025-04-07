using UnityEngine;
using System.Collections;

public class AbyssusAI : MonoBehaviour
{
    public Animator animator;
    public Transform player;
    public float detectRange = 15f;
    public float attackRange = 3f;
    public float moveSpeed = 2f;

    private bool isAttacking = false;
    private bool isActive = false;

    void Update()
    {
        if (!isActive) return;

        float distance = Vector3.Distance(transform.position, player.position);

        if (distance < detectRange && distance > attackRange)
        {
            // Walk toward player
            animator.SetBool("isWalking", true);
            transform.position = Vector3.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
            transform.LookAt(player);
        }
        else
        {
            // Stop walking
            animator.SetBool("isWalking", false);
        }

        if (distance <= attackRange && !isAttacking)
        {
            StartCoroutine(Attack());
        }
    }


    public void Activate()
    {
        isActive = true;
        Debug.Log("Abyssus has awakened!");
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");
        yield return new WaitForSeconds(2f); // wait for animation to finish
        isAttacking = false;
    }
}
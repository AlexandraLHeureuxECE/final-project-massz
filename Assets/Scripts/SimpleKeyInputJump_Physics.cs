using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SimpleKeyInputJump_Physics : MonoBehaviour
{
    public Animator characterAnimator;
    private Rigidbody rb;
    private Vector3 moveInput;
    public float moveSpeed = 6f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    private bool isGrounded;
    public float rotationSpeed = 2f;
    private bool isMovingForward = false;
    public TMP_Text ghostText1;

    void Start()
    {
        characterAnimator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float moveX = 0f;
        float moveZ = 0f;

        // Allow only forward movement until triggered
        if (!isMovingForward)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                moveZ = 1f;
                isMovingForward = true;
            }
        }
        else
        {
            moveX = Input.GetAxis("Horizontal");
            moveZ = Input.GetAxis("Vertical");

            if (moveX == 0 && moveZ == 0)
            {
                isMovingForward = false;
            }
        }

        moveInput = new Vector3(moveX, 0f, moveZ).normalized;

        // Rotate character if moving
        if (moveInput.magnitude > 0.1f)
        {
            Vector3 moveDir = transform.right * moveX + transform.forward * moveZ;
            Quaternion targetRotation = Quaternion.LookRotation(moveDir);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Ground check
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        // Jump
        if (isGrounded && Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, Mathf.Sqrt(jumpHeight * -2f * gravity), rb.linearVelocity.z);
            characterAnimator.SetTrigger("JumpTrigger");
        }

        characterAnimator.SetBool("isRunning", moveZ > 0);
    }

    void FixedUpdate()
    {
        // Ground check again for accuracy
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        // Movement
        Vector3 moveDir = (transform.right * moveInput.x + transform.forward * moveInput.z).normalized;
        Vector3 horizontalVelocity = moveDir * moveSpeed;

        float verticalVelocity = rb.linearVelocity.y;
        if (!isGrounded)
        {
            verticalVelocity += gravity * Time.fixedDeltaTime;
        }
        else if (verticalVelocity < 0)
        {
            verticalVelocity = -2f; // Ground stick
        }

        rb.linearVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ghost"))
        {
            ghostText1.text = "Ghost (>^^>) - Vaelros has taken over Zenland and taken Queen Lysara! We need your help. Beyond the gate is Scorched Ruins, a wasteland of lava and burning ruins. Pyron, the Flame Tyrant awaits you at the end of the obstacles.";
            StartCoroutine(HideTextAfterDelay(5f));
        }
    }

    private IEnumerator HideTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ghostText1.text = "";
    }
}

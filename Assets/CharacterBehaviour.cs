using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class SimpleKeyInputJump : MonoBehaviour
{
    public Animator characterAnimator;
    private CharacterController controller;
    private Vector3 moveInput;
    private Vector3 velocity;
    public float moveSpeed = 6f;
    public float jumpHeight = 2f;
    public float gravity = -9.81f;
    private bool isGrounded;
    public float rotationSpeed = 2f;
    private bool isMovingForward = false; // Track if character is moving forward
    public TMP_Text ghostText1;

    void Start()
    {
        characterAnimator = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        float moveX = 0f;
        float moveZ = 0f;

        // If character is not moving forward, only allow the Up key
        if (!isMovingForward)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                moveZ = moveSpeed;
                isMovingForward = true; // Enable full movement once moving forward
            }
        }
        else
        {
            // Once moving forward, enable all directions
            moveX = Input.GetAxis("Horizontal") * moveSpeed;
            moveZ = Input.GetAxis("Vertical") * moveSpeed;

            // Stop restricting movement if the player stops moving
            if (moveX == 0 && moveZ == 0)
            {
                isMovingForward = false;
            }
        }

        moveInput = transform.right * moveX + transform.forward * moveZ;
        controller.Move(moveInput * Time.deltaTime);

        // Rotate character in the direction of movement
        if (moveInput.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveInput);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }

        // Reset velocity when on the ground
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        // Jump when space is pressed
        if (Input.GetKeyDown(KeyCode.Space))
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            characterAnimator.SetTrigger("JumpTrigger");
        }

        // Apply gravity
        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);

        // Running animation only when moving forward
        characterAnimator.SetBool("isRunning", moveZ > 0);
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Ghost"))
        {
            ghostText1.text = "Ghost (>^^>) - Vaelros has taken over Zenland and taken Queen Lysara! We need your help. Beyond the gate is Scorched Ruins, a wasteland of lava and burning ruins. Pyron, the Flame Tyrant awaits you at the end of the obstacles.";
            StartCoroutine(HideTextAfterDelay(5f)); // Start coroutine to hide text
        }
    }

    private IEnumerator HideTextAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ghostText1.text = ""; // Clear the text after the delay
    }
}

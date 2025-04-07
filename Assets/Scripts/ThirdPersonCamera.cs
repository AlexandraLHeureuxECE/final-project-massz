using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 2f, -5f);
    public float rotationSpeed = 5f;
    public float sensitivity = 1.5f;

    private float mouseX;
    private float mouseY;

    void Start()
    {
        if (target == null) return;

        // Initialize camera angle to match target’s current rotation
        Vector3 angles = transform.eulerAngles;
        mouseX = angles.y;
        mouseY = angles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Mouse input
        mouseX += Input.GetAxis("Mouse X") * rotationSpeed * sensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * rotationSpeed * sensitivity;

        // Clamp vertical angle to avoid flipping
        mouseY = Mathf.Clamp(mouseY, -10f, 60f);

        // Apply rotation and position offset
        Quaternion rotation = Quaternion.Euler(mouseY, mouseX, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * 1.5f); // look slightly above center
    }
}

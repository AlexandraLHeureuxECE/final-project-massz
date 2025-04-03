using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaRise : MonoBehaviour
{
    public float minHeight = 100f;  // Starting position (100)
    public float maxHeight = 130f;  // Highest point (130)
    public float speed = 1f;        // Speed of movement

    private bool movingUp = true;

    void Start()
    {
        // Ensure the lava object starts at the correct position
        transform.position = new Vector3(transform.position.x, minHeight, transform.position.z);
    }

    void Update()
    {
        Vector3 position = transform.position;

        // Move up
        if (movingUp)
        {
            position.y += speed * Time.deltaTime;
            if (position.y >= maxHeight)
            {
                position.y = maxHeight;
                movingUp = false;
            }
        }
        // Move down
        else
        {
            position.y -= speed * Time.deltaTime;
            if (position.y <= minHeight)
            {
                position.y = minHeight;
                movingUp = true;
            }
        }

        // Apply the movement to the transform (the actual object)
        transform.position = position;
    }
}
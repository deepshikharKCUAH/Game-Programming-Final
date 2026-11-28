using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// CameraFollow Script
// Adapted from Press Start's YouTube Tutorial https://youtu.be/GTxiCzvYNOc
// Blame - Deepshikhar KC

public class CameraFollow : MonoBehaviour
{

    public GameObject followObject; // Character
    public Vector2 followOffset;
    public float speed = 3.0f;
    private Vector2 threshold;      // Creates boundary box for camera
    private Rigidbody2D rb;


    // Start is called before the first frame update
    void Start()
    {
        threshold = calculateThreshold();
        rb = followObject.GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {

        Vector2 follow = followObject.transform.position;

        // Distance of character on x and y axes
        float xDifference = Vector2.Distance(Vector2.right * transform.position.x, Vector2.right * follow.x);   
        float yDifference = Vector2.Distance(Vector2.up * transform.position.y, Vector2.right * follow.y);      

        Vector3 newPosition = transform.position;   // newPosition = Camera's current position.

        // Checking if character has moved past bounding box threshold
        if(Mathf.Abs(xDifference) >= threshold.x)
        {
            newPosition.x = follow.x;
        }

        if(Mathf.Abs(yDifference) >= threshold.y)
        {
            newPosition.y = follow.y;
        }

        // Matching camera's movement to speed of character
        float moveSpeed;
        if(rb.velocity.magnitude > speed)
        {
            moveSpeed = rb.velocity.magnitude;
        }
        else
        {
            moveSpeed = speed;
        }

            transform.position = Vector3.MoveTowards(transform.position, newPosition, moveSpeed * Time.deltaTime);
    }

    private Vector3 calculateThreshold()
    {
        Rect aspectRatio = Camera.main.pixelRect;

        // Defines the dimensions of the Main Camera
        Vector2 t = new Vector2(Camera.main.orthographicSize * aspectRatio.width / aspectRatio.height, Camera.main.orthographicSize);

        // Applies the offset for the bounding box
        t.x -= followOffset.x;
        t.y -= followOffset.y;

        return t;
    }

    
    
    // Debug: Shows the outline of the threshold for camera movement
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector2 border = calculateThreshold();
        Gizmos.DrawWireCube(transform.position, new Vector3(border.x * 2, border.y * 2, 1));
    }
  
}

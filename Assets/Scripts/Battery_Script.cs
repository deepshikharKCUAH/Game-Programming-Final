using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Battery_Script : MonoBehaviour
{


    
    public float speed = 0.5f;
    public float leftAndRightEdge = 0f;
    public float upperBound = 0.1f;
    public float lowerBound = -0.1f;
    

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Basic Movement
        Vector3 pos = transform.position;
        pos.y += speed * Time.deltaTime;
        transform.position = pos;

        // Changing Direction at the edges
        if (pos.y < lowerBound)
        {
            speed = Mathf.Abs(speed);
        }
        else if (pos.y > upperBound)
        {
            speed = -Mathf.Abs(speed);
        }

        //// Flip the sprite to match the direction
        //if (speed != 0f)
        //{
        //    spriteRenderer.flipX = speed > 0f;
        //}
    }




    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(this.gameObject); // Destructor

        }
    }


    

}

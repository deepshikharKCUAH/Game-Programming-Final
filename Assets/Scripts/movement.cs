
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    private Rigidbody2D rb;
    private bool isGrounded = false;

    private SpriteRenderer spriteRenderer;
    private Animator anim;

    void Start()
    {
        // Get the Rigidbody2D attached to the player
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        
    }

    void Update()
    {
        // Jump when W is pressed and the player is grounded
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }
    }

    void FixedUpdate()
    {
        // Get horizontal input
        float horizontalInput = Input.GetAxis("Horizontal");

        // Play walking animation
        anim.SetBool("Walking", Mathf.Abs(horizontalInput) > 0.0f);

        // Move using Rigidbody2D physics
        rb.velocity = new Vector2(
            horizontalInput * speed,
            rb.velocity.y
        );

        // Flip the sprite to match the direction
        if (speed != 0f)
        {
            spriteRenderer.flipX = horizontalInput < 0f;
        }
    }

    // Check whether the player touches the ground
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if(collision.gameObject.CompareTag("Hazard"))
        {
            GameObject player_health_GO = GameObject.FindWithTag("Health");
            
            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();

            player_health.Damage();

        }
    }

    // Check when the player leaves the ground
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    // Checking to see if the player is still colliding with the ground
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            GameObject player_health_GO = GameObject.FindWithTag("Health");

            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();

            player_health.Damage();

        }
    }
}


using System.Collections;
using System.Collections.Generic;
using UnityEditor.UI;
using UnityEngine;

public class movement : MonoBehaviour
{
    public float speed = 5f;
    public float jumpForce = 5f;

    private Rigidbody2D rb;
    private bool isGrounded = false;

    private SpriteRenderer spriteRenderer;
    private Animator anim;

    private bool isHit;
    private bool invincible;
    private float time = 0.0f;

    public projectile proj;
    public Transform Launch;

    void Start()
    {
        // Get the Rigidbody2D attached to the player
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

        isHit = false;
        invincible = false;

        
    }

    void Update()
    {
        // Jump when W is pressed and the player is grounded
        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            isGrounded = false;
        }

        // Giving player I-frames for 3 seconds
        if(isHit && time < 2.0f)
        {
            invincible = true;
            spriteRenderer.color = new Color(255, 0, 0, 255);
            time += Time.deltaTime;

        }
        else
        {
            isHit = false;
            invincible = false;
            spriteRenderer.color = new Color(255, 255, 255, 255);
            time = 0.0f;
        }

        // Fire projectile
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(proj, Launch.position, transform.rotation);

            // Damage Player
            GameObject player_health_GO = GameObject.FindWithTag("Health");
            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();
            player_health.Damage();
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
            //spriteRenderer.flipX = horizontalInput < 0f;

            if (horizontalInput > 0f)
            {
                transform.rotation = Quaternion.Euler(0, 180, 0);
            }
            else if(horizontalInput < 0f)
            {
                transform.rotation = Quaternion.Euler(0, 0, 0);
            }
        }
    }

    // Check whether the player touches the ground or hits an enemy or a battery
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }

        if(collision.gameObject.CompareTag("Hazard") && invincible == false)
        {
            GameObject player_health_GO = GameObject.FindWithTag("Health");
            
            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();

            player_health.Damage();

            isHit = true;
            invincible = true;

        }

        if(collision.gameObject.CompareTag("Battery"))
        {
            GameObject player_health_GO = GameObject.FindWithTag("Health");
            
            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();

            player_health.Heal();
            // Debug.Log("Healing");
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

    // Check if player hits spikes OR battery
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Hazard") && invincible == false)
        {
            GameObject player_health_GO = GameObject.FindWithTag("Health");

            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();

            player_health.Damage();

            isHit = true;
            invincible = true;

        }

        if(collision.gameObject.CompareTag("Battery"))
        {
            GameObject player_health_GO = GameObject.FindWithTag("Health");
            
            PlayerHealth player_health = player_health_GO.GetComponent<PlayerHealth>();

            player_health.Heal();
            // Debug.Log("Healing");
        }
    }
}

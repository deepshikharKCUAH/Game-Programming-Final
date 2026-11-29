using System.Collections;
using System.Collections.Generic;
using UnityEngine;


// Projectile Script
// Blame - Deepshikhar KC

public class projectile : MonoBehaviour
{
    public float speed = 5f;
    private SpriteRenderer spriteRenderer;
    


    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        
        transform.position += -transform.right * Time.deltaTime * speed;
        spriteRenderer.flipX = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!collision.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
            
    }
}

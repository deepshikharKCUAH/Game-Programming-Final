using UnityEngine;

public class EnemyMovement2 : MonoBehaviour
{
    public float speed = 5f;
    public float leftAndRightEdge = 10f;
    public float upperBound = 2f;
    public float lowerBound = -4f;
    public float changeDirChance = 0.01f;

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

    void FixedUpdate()
    {
        //// Random direction change
        //if (Random.value < changeDirChance)
        //{
        //    speed *= -1;
        //}
    }

    // See if enemy has collided with projectile
    private void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject collidedWith = collision.gameObject;

        if (collidedWith.CompareTag("Projectile"))
        {
            Destroy(gameObject);
        }
    }
}
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float speed = 1f;
    //public float leftAndRightEdge = 10f;
    public float changeDirChance = 0.25f;
    public float dirThreshold = 3f;
    public Vector3 startPos;

    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPos = transform.position;
    }

    void Update()
    {
        // Basic Movement
        Vector3 pos = transform.position;
        pos.x += speed * Time.deltaTime;
        transform.position = pos;


        // Changing Direction when threshold is reached
        if (Mathf.Abs(startPos.x - pos.x) > dirThreshold)
        {
            speed = -speed;
        }


        // Flip the sprite to match the direction
        if (speed != 0f)
        {
            spriteRenderer.flipX = speed > 0f;
        }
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

    //void FixedUpdate()
    //{
    //    // Random direction change
    //    if (Random.value < changeDirChance)
    //    {
    //        speed *= -1;
    //    }
    //}
}
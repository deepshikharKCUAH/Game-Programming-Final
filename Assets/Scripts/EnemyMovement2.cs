using UnityEngine;

public class EnemyMovement2 : MonoBehaviour
{
    public float speed = 1f;
    public float leftAndRightEdge = 10f;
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
        pos.x += speed * Time.deltaTime;
        transform.position = pos;

        // Changing Direction at the edges
        if (pos.x < -leftAndRightEdge)
        {
            speed = Mathf.Abs(speed);
        }
        else if (pos.x > leftAndRightEdge)
        {
            speed = -Mathf.Abs(speed);
        }

        // Flip the sprite to match the direction
        if (speed != 0f)
        {
            spriteRenderer.flipX = speed < 0f;
        }
    }

    void FixedUpdate()
    {
        // Random direction change
        if (Random.value < changeDirChance)
        {
            speed *= -1;
        }
    }
}
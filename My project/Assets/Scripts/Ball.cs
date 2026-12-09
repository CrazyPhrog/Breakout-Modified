using UnityEngine;

public class Ball : MonoBehaviour
{
    public Blocks block;
    public float speed = 5f;

    private Vector2 direction = Vector2.up;
    private SpriteRenderer visual;

    void Awake()
    {
        visual = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        // Small steps help prevent the ball from skipping through the block.
        float distance = speed * Time.deltaTime;
        int steps = Mathf.Max(1, Mathf.CeilToInt(distance / 0.05f));

        for (int i = 0; i < steps; i++)
        {
            transform.position +=
                (Vector3)(direction * distance / steps);

            CheckWalls();
            CheckBlock();
        }
    }

    void CheckWalls()
    {
        Bounds bounds = visual.bounds;

        if (bounds.min.y <= -4f && direction.y < 0)
            direction.y = Mathf.Abs(direction.y);

        if (bounds.max.y >= 4f && direction.y > 0)
            direction.y = -Mathf.Abs(direction.y);
    }

    void CheckBlock()
    {
        if (block == null || block.state == Blocks.BlockState.Broken)
            return;

        Bounds ballBounds = visual.bounds;
        Bounds blockBounds =
            block.GetComponent<SpriteRenderer>().bounds;

        if (!ballBounds.Intersects(blockBounds))
            return;

        Vector3 position = transform.position;

        // This simple test uses vertical movement only.
        if (direction.y > 0)
        {
            position.y =
                blockBounds.min.y - ballBounds.extents.y - 0.01f;
        }
        else
        {
            position.y =
                blockBounds.max.y + ballBounds.extents.y + 0.01f;
        }

        transform.position = position;
        direction.y = -direction.y;
        block.ReceiveHit();
    }
}
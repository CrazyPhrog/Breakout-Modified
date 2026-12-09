using UnityEngine;
using System.Collections;

public class BallController : MonoBehaviour
{
    public Vector2 Direction;
    public float Speed;
    public Transform paddle;
    private Rigidbody2D rb2D;
    private SpriteRenderer spriteRenderer;

    [Header("Difficulty")]
    public float speedIncrease = 0.5f;
    public float maximumSpeed = 12f;

    void Awake()
    {
        Util.GetComponentIfNull<SpriteRenderer>(this, ref spriteRenderer); 
        rb2D = GetComponent<Rigidbody2D>();//Check for null?
    }

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// FixedUpdate uses physics
    /// </summary>
    void FixedUpdate()
    {
        if (rb2D == null || spriteRenderer == null)
            return;

        if (GameManager.Instance.State != BreakoutGameState.Playing)
            return;

        Camera camera = Camera.main;

        // Distance from the camera to the ball's XY plane.
        float depth = transform.position.z -
                      camera.transform.position.z;

        Vector3 bottomLeft = camera.ViewportToWorldPoint(
            new Vector3(0, 0, depth));

        Vector3 topRight = camera.ViewportToWorldPoint(
            new Vector3(1, 1, depth));

        float halfWidth = spriteRenderer.bounds.extents.x;
        float halfHeight = spriteRenderer.bounds.extents.y;

        Vector2 position = rb2D.position;

        // Bottom contact is a miss, not a bounce.
        if (position.y - halfHeight <= bottomLeft.y)
        {
            GameManager.Instance.LoseBall();

            if (GameManager.Instance.State ==
                BreakoutGameState.Playing)
            {
                ResetAfterMiss();
            }

            return;
        }

        // Reflect only when moving toward the wall.
        if (position.x - halfWidth <= bottomLeft.x &&
            Direction.x < 0)
        {
            position.x = bottomLeft.x + halfWidth;
            Direction.x = Mathf.Abs(Direction.x);
        }

        if (position.x + halfWidth >= topRight.x &&
            Direction.x > 0)
        {
            position.x = topRight.x - halfWidth;
            Direction.x = -Mathf.Abs(Direction.x);
        }

        if (position.y + halfHeight >= topRight.y &&
            Direction.y > 0)
        {
            position.y = topRight.y - halfHeight;
            Direction.y = -Mathf.Abs(Direction.y);
        }

        rb2D.MovePosition(
            position + Direction * Speed * Time.fixedDeltaTime);
    }

    /// <summary>
    /// Adds a bit of randomness to the ball bounce collision
    /// </summary>
    public void UpdateBallCollisionRandomFuness()
    {
        /// 
        /// Adds a bit of entropy to bounce nothing should be perfect
        /// 
        /// 
        this.Direction.y *= GetReflectEntropy();
    }


    private float GetReflectEntropy()
    {
        return -1 + ((Random.Range(0, 3) - 1) * 0.1f); //return -.9, -1 or -1.1
    }

    public void RelfectY()
    {
        this.Direction.y *= -1;
    }

    public void RelfectX()
    {
        this.Direction.x *= -1;
    }

    void ResetAfterMiss()
    {
        SpriteRenderer paddleRenderer =
            paddle.GetComponent<SpriteRenderer>();

        float ballHalfHeight =
            spriteRenderer.bounds.extents.y;

        Vector2 resetPosition = new Vector2(
            paddle.position.x,
            paddleRenderer.bounds.max.y +
            ballHalfHeight + 0.1f);

        rb2D.linearVelocity = Vector2.zero;
        rb2D.angularVelocity = 0f;
        rb2D.position = resetPosition;

        Direction = new Vector2(0.5f, 1f).normalized;
    }

    public void IncreaseSpeed()
    {
        Speed = Mathf.Min(Speed + speedIncrease, maximumSpeed);
    }

}

using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SkeletonAI : MonoBehaviour
{
    public Transform leftPoint;
    public Transform rightPoint;
    public float patrolSpeed = 2f;
    public float chaseSpeed = 3f;
    public float chaseRange = 5f;

    public Transform player;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundLayer;

    private Rigidbody2D rb;
    private Animator animator;
    private bool movingRight = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void FixedUpdate()
    {
        if (player != null && Vector2.Distance(transform.position, player.position) <= chaseRange)
        {
            Chase();
        }
        else
        {
            Patrol();
        }


    }

    void Patrol()
    {
        float dir = movingRight ? 1f : -1f;
        rb.linearVelocity = new Vector2(dir * patrolSpeed, rb.linearVelocity.y);

        // Turn at patrol points
        if (movingRight && transform.position.x > rightPoint.position.x)
            FlipDirection();
        else if (!movingRight && transform.position.x < leftPoint.position.x)
            FlipDirection();
    }

    void Chase()
    {
        float dir = Mathf.Sign(player.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(dir * chaseSpeed, rb.linearVelocity.y);

        if ((dir > 0 && !movingRight) || (dir < 0 && movingRight))
            FlipDirection();
    }

    void FlipDirection()
    {
        movingRight = !movingRight;
        var scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

   
}
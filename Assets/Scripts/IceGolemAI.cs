using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class IceGolemAI : MonoBehaviour
{
    [Header("Target")]
    public Transform player;

    [Header("Movement")]
    public float walkSpeed = 1.5f;
    public float detectRange = 7f;
    public float stopDistance = 4f;

    [Header("Attack")]
    public float attackCooldown = 2f;
    public GameObject iceProjectilePrefab;
    public Transform shootPoint;

    private Rigidbody2D rb;
    private float lastAttackTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (player == null)
        {
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > detectRange)
        {
         
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
        }
        else if (dist > stopDistance)
        {
      
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            rb.linearVelocity = new Vector2(dir * walkSpeed, rb.linearVelocity.y);

            FaceDirection(dir);
        }
        else
        {
     
            rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            FaceDirection(Mathf.Sign(player.position.x - transform.position.x));
            TryAttack();
        }
    }

    void FaceDirection(float dir)
    {
        if (dir == 0f) return;

        Vector3 scale = transform.localScale;
        if (dir > 0f && scale.x < 0f)
        {
            scale.x *= -1f;
        }
        else if (dir < 0f && scale.x > 0f)
        {
            scale.x *= -1f;
        }
        transform.localScale = scale;
    }

    void TryAttack()
    {
        if (Time.time - lastAttackTime < attackCooldown) return;
        lastAttackTime = Time.time;

        Shoot();
    }

    void Shoot()
    {
        if (iceProjectilePrefab == null || shootPoint == null || player == null)
            return;

        GameObject proj = Instantiate(
            iceProjectilePrefab,
            shootPoint.position,
            Quaternion.identity
        );

        IceProjectile p = proj.GetComponent<IceProjectile>();
        if (p != null)
        {
            float dir = Mathf.Sign(player.position.x - transform.position.x);
            p.Launch(dir);
        }
    }
}
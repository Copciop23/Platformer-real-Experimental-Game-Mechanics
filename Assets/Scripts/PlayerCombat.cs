using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    public Animator animator;
    public int punchDamage = 1;
    public float punchRange = 0.8f;
    public float punchRadius = 0.4f;
    public float punchCooldown = 0.4f;
    public LayerMask enemyLayer;

    private float lastPunchTime;

    void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Time.time - lastPunchTime < punchCooldown) return;


        if (Input.GetButtonDown("Fire1"))
        {
            lastPunchTime = Time.time;
            if (animator != null)
            {
                animator.SetTrigger("Punch");
            }

            DoPunchHit();
        }
    }

    void DoPunchHit()
    {
   
        float dir = Mathf.Sign(transform.localScale.x);
        Vector2 center = (Vector2)transform.position + new Vector2(dir * punchRange, 0f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(center, punchRadius, enemyLayer);

        foreach (var hit in hits)
        {
            EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
                enemy.TakeDamage(punchDamage);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        float dir = Mathf.Sign(transform.localScale.x);
        Vector2 center = (Vector2)transform.position + new Vector2(dir * punchRange, 0f);
        Gizmos.DrawWireSphere(center, punchRadius);
    }
}
using UnityEngine;

public class IceProjectile : MonoBehaviour
{
    public float speed = 6f;
    public int damage = 1;
    public float lifeTime = 4f;

    private Vector2 direction = Vector2.right;

    public void Launch(float dir)
    {

        direction = new Vector2(Mathf.Sign(dir), 0f);
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
           
            return;
        }


        PlayerHealth ph = other.GetComponent<PlayerHealth>();
        if (ph == null)
        {
            ph = other.GetComponentInParent<PlayerHealth>();
        }

        if (ph != null)
        {
            Debug.Log("IceProjectile hit player, dealing " + damage);
            ph.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }


        if (!other.isTrigger)
        {
      
            Destroy(gameObject);
        }
    }
}
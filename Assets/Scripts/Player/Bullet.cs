using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float direction = 1f; // 1 = right, -1 = left
    public float speed = 10f;
    public float damage = 1f;
    public float playerScale = 0f;



    private Rigidbody2D rb2d;

    void Start()
    {
        playerScale = transform.localScale.x;

        rb2d = GetComponent<Rigidbody2D>();
        rb2d.linearVelocity = transform.right * speed * direction;
        Destroy(gameObject, 5f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Try Enemy
        Enemy e = collision.GetComponent<Enemy>();
        if (e != null)
        {
            e.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // Try BasicEnemy
        BasicEnemy be = collision.GetComponent<BasicEnemy>();
        if (be != null)
        {
            be.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        
    }

    void Update()
    {
        if (direction < 0f)
        {
            transform.localScale = new Vector2(-playerScale, transform.localScale.y);
        }
        else if (direction > 0)
            transform.localScale = new Vector2(playerScale, transform.localScale.y);

    }

}

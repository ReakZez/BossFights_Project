using UnityEngine;

public class BasicEnemy : MonoBehaviour
{

    public float maxHealth = 100f;
    public float  currentHealth;
    public Transform leftPoint;
    public Transform rightPoint;
    public float moveSpeed = 2f;
    private Rigidbody2D rb2d;
    private bool movingRight = true;
    private SpriteRenderer spriteRenderer;





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();


        currentHealth = maxHealth;
    }

    private void FixedUpdate()
    {
        Patrol();
    }
    void Update()
    {
       
        Transform target = movingRight ? rightPoint : leftPoint;
    }


    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        Debug.Log(gameObject.name + "took" + amount + "Damage, remaining health:" + currentHealth);

        Flash();

        if (currentHealth <= 0)
        {
            Die();

        }
        
    }

    void Die()
    {
        Debug.Log(gameObject.name + " died!");
        Destroy(gameObject);
    }

    void Patrol()
    {
        // Move
        rb2d.linearVelocity = new Vector2(movingRight ? moveSpeed : -moveSpeed, rb2d.linearVelocity.y);

        // Turn around when reaching the boundary
        if (movingRight && transform.position.x >= rightPoint.position.x)
            movingRight = false;
        else if (!movingRight && transform.position.x <= leftPoint.position.x)
            movingRight = true;

        // Flip sprite
        transform.localScale = new Vector2(movingRight ? Mathf.Abs(transform.localScale.x)
                                                       : -Mathf.Abs(transform.localScale.x),
                                           transform.localScale.y);
    }

    private void Flash()
    {
        spriteRenderer.color = Color.red; // enemy turns red when hit
        Invoke("ResetColor", 0.1f);       // after 0.1 seconds, go back
    }

    private void ResetColor()
    {
        spriteRenderer.color = Color.white; // original color
    }




}

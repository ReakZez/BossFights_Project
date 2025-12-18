using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    private SpriteRenderer sr;
    private Color hurtColor = Color.red;
    public float flashDuration = 0.15f;

    public Animator anim;

    public bool IsDead { get; private set; }


    private void Start()
    {
        currentHealth = maxHealth;
        sr = GetComponent<SpriteRenderer>();
        anim = GetComponent<Animator>();

    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        currentHealth -= amount;
        Debug.Log("Player took " + amount + " damage. Health now: " + currentHealth);

        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    private System.Collections.IEnumerator FlashRed()
    {
        sr.color = hurtColor;          // turn red
        yield return new WaitForSeconds(flashDuration);
        sr.color = Color.white;        // back to normal
    }


    void Die()
    {
        if (IsDead) return;      
        IsDead = true;
        var move = GetComponent<PlayerMovement>();
        if (move != null) move.enabled = false;

        var weapon = GetComponent<WeaponSystem>();
        if (weapon != null) weapon.enabled = false;

        anim.SetTrigger("Die");
        FindFirstObjectByType<GameUIManager>()?.GameOver();

    }




    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the player touched an enemy or boss
        if (collision.CompareTag("Enemy") || collision.CompareTag("Boss") || collision.CompareTag("BasicEnemy"))
        {
            PlayerHealth health = GetComponent<PlayerHealth>();
            if (health != null)
            {
                health.TakeDamage(1); // or whatever damage you want
            }
        }
    }
}
    

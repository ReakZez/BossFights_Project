using UnityEngine;

public class Enemy : MonoBehaviour
{
   

    public float maxHealth = 40f;
    private float currentHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;

    }

    // Update is called once per frame
    void Update()
    {
        
    }



    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        Debug.Log(gameObject.name + "took" + amount + "Damage, remaining health:" + currentHealth);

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
}

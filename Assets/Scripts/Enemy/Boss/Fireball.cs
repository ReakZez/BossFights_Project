using UnityEngine;

public class Fireball : MonoBehaviour
{
    public int damage = 1;
    public float lifetime = 7f;

    public LayerMask impactMask;


    void Start()
    {
        Destroy(gameObject, lifetime);
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        // If hit player
        if (collision.collider.CompareTag("Player"))
        {
            collision.collider.GetComponent<PlayerHealth>()?.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // If hit ground OR one-way platform (by layer mask)
        if (((1 << collision.collider.gameObject.layer) & impactMask) != 0)
        {
            Destroy(gameObject); // or play explosion then destroy
            return;
        }
    }

}

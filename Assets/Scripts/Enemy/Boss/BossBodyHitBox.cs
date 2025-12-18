using UnityEngine;

public class BossBodyHitbox : MonoBehaviour
{
    public BossEngine boss;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("PlayerBullet")) return;

        if (boss.currentPhase != BossEngine.BossPhase.Phase2) return;

        Bullet bullet = collision.GetComponent<Bullet>();
        if (bullet == null) return;

        boss.TakeDamage(bullet.damage);
        Destroy(collision.gameObject);
    }
}

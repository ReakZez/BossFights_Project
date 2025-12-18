using UnityEngine;
using System.Collections;

public class BossEngine : MonoBehaviour
{

    [Header("Phase Visuals")]
    public Color phase1Color = Color.white;
    public Color phase2Color = Color.red;


    [Header("Phase 2 Attacks")]
    public Transform feetPoint;                 // for shockwaves + ground checks
    public float phase2ShockwaveInterval = 7f;
    public float phase2EnemySpawnInterval = 10f;

    private float nextPhase2ShockwaveTime;
    private float nextPhase2EnemySpawnTime;

    public GameObject basicEnemyPrefab;         // your BasicEnemy prefab
    public Transform enemySpawnPoint;           // optional (else use feetPoint)
    private Transform player;                   // reference to player
    private bool isBursting = false;
    private bool isDead = false;



    [Header("Health")]
    public float maxHealth = 1000;
    public float currentHealth;

    private Rigidbody2D rb2d;
    private SpriteRenderer spriteRenderer;
    public Animator anim;
    
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.1f;



    [Header("Fireball Attack")]
    public GameObject fireballPrefab;
    public Transform[] spawnPoints;
    public float fireInterval = 8f;
    private float nextFireTime = 0f;

    [Header("Jump Smash")]
    public Transform shockwaveSpawnPoint;
    public GameObject shockwavePrefab;
    public float jumpForce = 15f;
    public float jumpInterval = 5f;
    private float nextJumpTime = 0f;


    [Header("Hitboxes")]
    public GameObject headHitbox;
    public GameObject bodyHitbox;

    public enum BossPhase
    {
        Phase1,
        Phase2
    }

    public BossPhase currentPhase = BossPhase.Phase1;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        spriteRenderer.color = phase1Color;

        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        anim = GetComponent<Animator>();

        rb2d = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;

        // Phase 1 setup
        currentPhase = BossPhase.Phase1;
        headHitbox.SetActive(true);
        bodyHitbox.SetActive(false);

    }

    
    void Update()
    {

       
        if (isDead) return;

        // Fireballs
        if (Time.time >= nextFireTime)
        {
            ShootFireballs();
            nextFireTime = Time.time + fireInterval;
        }

        // Jump smash
        if (Time.time >= nextJumpTime)
        {
            StartCoroutine(JumpAndSpawnShockwave());
            nextJumpTime = Time.time + jumpInterval;
        }



        if (currentPhase == BossPhase.Phase2)
        {
            if (Time.time >= nextPhase2ShockwaveTime && !isBursting)
            {
                StartCoroutine(ShockwaveBurst());
                nextPhase2ShockwaveTime = Time.time + phase2ShockwaveInterval;
            }

            if (Time.time >= nextPhase2EnemySpawnTime)
            {
                // call your spawn enemy function
                nextPhase2EnemySpawnTime = Time.time + phase2EnemySpawnInterval;
            }
        }

    }


    public void TakeDamage(float amount)
    {
        currentHealth -= amount;
        Flash();
        Debug.Log(gameObject.name + "took" + amount + "Damage, remaining health:" + currentHealth);

        // Enter phase 2 at 50%
        if (currentPhase == BossPhase.Phase1 && currentHealth <= maxHealth * 0.5f)
        {
            EnterPhase2();
        }

        if (currentHealth <= 0)
            Die();
    }


    private void Flash()
    {
        spriteRenderer.color = Color.red;
        Invoke("ResetColor", 0.1f);
    }

    private void ResetColor()
    {
        spriteRenderer.color = (currentPhase == BossPhase.Phase2) ? phase2Color : phase1Color;
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // stop all attack coroutines
        StopAllCoroutines();

        // disable hitboxes so bullets stop interacting
        if (headHitbox) headHitbox.SetActive(false);
        if (bodyHitbox) bodyHitbox.SetActive(false);

        // freeze physics so he doesn't slide / fall through
        if (rb2d != null)
        {
            rb2d.linearVelocity = Vector2.zero;
            rb2d.angularVelocity = 0f;
            rb2d.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        // play death animation
        if (anim != null)
            anim.SetTrigger("Dead");

        // optional: destroy after animation finishes (see below)
    }

    private void ShootFireballs()
    {
        foreach (Transform spawn in spawnPoints)
        {
            Instantiate(fireballPrefab, spawn.position, Quaternion.identity);
        }
    }


    public void SpawnShockwave()
    {
        GameObject wave = Instantiate(shockwavePrefab, shockwaveSpawnPoint.position, Quaternion.identity);
    }




    private IEnumerator JumpAndSpawnShockwave()
    {
        //Debug.Log("Jump smash started");

        rb2d.linearVelocity = Vector2.zero;
        rb2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        yield return new WaitUntil(() => rb2d.linearVelocity.y < 0);
        //Debug.Log("Boss falling");

        yield return new WaitUntil(() => Mathf.Abs(rb2d.linearVelocity.y) < 0.1f);
        //Debug.Log("Boss landed");

        GameObject wave = Instantiate(
            shockwavePrefab,
            shockwaveSpawnPoint.position,
            Quaternion.identity
        );

        //Debug.Log("Shockwave spawned");

        wave.GetComponent<Shockwave>().SetDirection(-1);
    }

    /*public bool CanTakeHeadDamage()
    {
        float healthPercent = currentHealth / maxHealth;
        return healthPercent > 0.5f;
    }*/

    private void EnterPhase2()
    {

        currentPhase = BossPhase.Phase2;
        Debug.Log("Boss entered PHASE 2!");

        // 🔴 CHANGE BODY COLOR
        spriteRenderer.color = phase2Color;

        jumpInterval = 3f;

        nextPhase2ShockwaveTime = Time.time;
        nextPhase2EnemySpawnTime = Time.time + phase2EnemySpawnInterval;

        headHitbox.SetActive(false);
        bodyHitbox.SetActive(true);


    }


    bool IsGrounded()
    {
        return Physics2D.Raycast(feetPoint.position, Vector2.down, groundCheckDistance, groundLayer);
    }


    private IEnumerator ShockwaveBurst()
    {
        isBursting = true; //for doing the burst when he enter phase2

        for (int i = 0; i < 3; i++)
        {
            SpawnShockwaveAtFeet();
            yield return new WaitForSeconds(0.65f); // spacing between shots
        }

        isBursting = false;
    }


    private void SpawnShockwaveAtFeet()
    {
        Vector3 pos = feetPoint.position;
        GameObject wave = Instantiate(shockwavePrefab, pos, Quaternion.identity);

        // choose direction relative to player
        int dir = (player != null && player.position.x < transform.position.x) ? -1 : 1;
        wave.GetComponent<Shockwave>().SetDirection(dir);
    }


    public void Anim_DeathFinished()
    {
        // show victory UI + sound
        FindFirstObjectByType<GameUIManager>()?.Victory();

        VictoryUI ui = FindFirstObjectByType<VictoryUI>();
        if (ui != null) ui.ShowVictory();

         
         Destroy(gameObject);
    }



}

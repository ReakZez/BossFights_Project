using UnityEngine;

public class WeaponSystem : MonoBehaviour
{


    [Header("Audio")]
    public AudioSource shootAudio;


    public Animator anim;
    public Transform firePoint;

    // Weapon system
    public WeaponData[] weapons;
    private int currentWeaponIndex = 0;
    private WeaponData currentWeapon;

    // Firing
    private float nextFireTime = 0f;

    // Charging
    private bool isCharging = false;
    private float chargeStartTime;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        anim = GetComponentInParent<Animator>();

        if (shootAudio == null)
            shootAudio = GetComponent<AudioSource>();


        if (weapons.Length > 0)
            currentWeapon = weapons[currentWeaponIndex];
    }

    // Update is called once per frame
    void Update()
    {
        HandleShooting();
        HandleWeaponSwitch();
    }

    // Shooting and Charging
    void HandleShooting()
    {
        if (currentWeapon.isChargeWeapon && shootAudio.isPlaying)
            shootAudio.Stop();

        if (!currentWeapon.isChargeWeapon)
        {
            if (Input.GetKey(KeyCode.Z))
            {
                if (!shootAudio.isPlaying)
                    shootAudio.Play();
            }
            else
            {
                if (shootAudio.isPlaying)
                    shootAudio.Stop();
            }
        }

        float facing = Mathf.Sign(transform.parent.localScale.x);

        // Normal weapons: hold Z to fire
        if (!currentWeapon.isChargeWeapon && Input.GetKey(KeyCode.Z) && Time.time >= nextFireTime)
        {

            Shoot(facing);
            nextFireTime = Time.time + currentWeapon.fireRate;
            

        }

        // Start charging
        if (currentWeapon.isChargeWeapon && Input.GetKeyDown(KeyCode.Z))
        {
            isCharging = true;
            chargeStartTime = Time.time;
        }

        // Release charge
        if (currentWeapon.isChargeWeapon && Input.GetKeyUp(KeyCode.Z))
        {
            if (Time.time < nextFireTime)
            {


                isCharging = false; // cooldown active
                return;
                
            }

            isCharging = false;
            float chargeDuration = Time.time - chargeStartTime;

            // Minimum charge time (optional)
            float minChargeTime = 0.2f;

            if (chargeDuration >= currentWeapon.maxChargeTime && chargeDuration >= minChargeTime)
            {
                ShootCharged(facing);
                
            }
            else
            {
                Shoot(facing);
            }

            // Apply cooldown after firing
            nextFireTime = Time.time + currentWeapon.fireRate;
        }
    }

    // Shoot normal bullets (supports spread)
    void Shoot(float facing)
    {
        for (int i = 0; i < currentWeapon.bulletCount; i++)
        {
            float angleOffset = (i - (currentWeapon.bulletCount - 1) / 2f) * currentWeapon.spreadAngle;
            Quaternion rot = Quaternion.Euler(0, 0, angleOffset);

            GameObject bullet = Instantiate(currentWeapon.bulletPrefab, firePoint.position, rot);
            anim.SetTrigger("Shoot");
            Bullet b = bullet.GetComponent<Bullet>();
            b.direction = facing;
            b.speed = currentWeapon.bulletSpeed;
            b.damage = currentWeapon.damage;
        }
    }

    // Shoot charged bullet
    void ShootCharged(float facing)
    {
        if (currentWeapon.chargedBulletPrefab == null) return;

        GameObject bulletObj = Instantiate(currentWeapon.chargedBulletPrefab, firePoint.position, Quaternion.identity);
        anim.SetTrigger("Shoot");
        Bullet b = bulletObj.GetComponent<Bullet>();
        b.direction = facing;
        b.speed = currentWeapon.bulletSpeed * 0.6f;   // slower but powerful
        b.damage = currentWeapon.damage * 1;          // stronger
    }

    // Weapon switching (Tab)
    void HandleWeaponSwitch()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            currentWeaponIndex++;
            if (currentWeaponIndex >= weapons.Length)
                currentWeaponIndex = 0;

            currentWeapon = weapons[currentWeaponIndex];
        }
    }
}

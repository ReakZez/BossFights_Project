using UnityEngine;

[CreateAssetMenu(menuName = "PlayerWeapons/Weapon")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public GameObject bulletPrefab;
    public float fireRate;
    public float bulletSpeed ;
    public int damage;


    public int bulletCount = 5;
    public float spreadAngle = 15f;


    
    public bool isChargeWeapon= false;
    public float maxChargeTime = 1f;
    public GameObject chargedBulletPrefab;


}

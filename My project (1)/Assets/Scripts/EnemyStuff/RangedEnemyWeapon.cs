using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RangedEnemyWeapon : MonoBehaviour
{
    [Header("Object Refrences")]
    public GameObject projectile;
    public Transform firePoint;
   

    [Header("Meta Attributes")]
    public bool canFire = false;
    public bool fireDisable = false;
    public bool holdToAttack = true;
    public bool reloading = false;
    public bool equipped = false;
    public string weaponName;

    [Header("Weapon Stats")]
    [SerializeField] private float projLifespan;
    [SerializeField] private float projVelocity;
    [SerializeField] private float reloadCooldown;
    [SerializeField] private float rof;
    [SerializeField] private int maxDmg;
    [SerializeField] private int minDmg;

    [Header("Public Weapon Stats")]
    public int clip;
    public int clipSize;
    public int knockbackForce;


    void Start()
    {
        firePoint = transform.GetChild(0);        
        canFire = true;
        GetComponent<Collider2D>().isTrigger = true;

    }
    public void Reload()
    {
        if (clip >= clipSize)
            return;

        int reloadCount = clipSize - clip;

        clip += reloadCount;


        reloading = true;
        canFire = false;
        Invoke(nameof(ReloadingCooldown), reloadCooldown);
    }

    public void Fire()
    {
        if (clip > 0 && canFire && !reloading && !fireDisable)
        {
            GameObject p = Instantiate(projectile, firePoint.position, transform.rotation);
            p.GetComponent<Rigidbody2D>().AddForce(firePoint.transform.up * projVelocity);
            p.GetComponent<BulletDmg>().bulletDmg = (int)Random.Range(minDmg, maxDmg);
            p.GetComponent<BulletDmg>().bulletKnockback = knockbackForce;
            Destroy(p, projLifespan);
            clip--;
           
            canFire = false;
            Invoke(nameof(CooldownFire), rof);
        }
        else if (clip == 0)
        {
            Reload();
        }
        else if(fireDisable)
        {
            Debug.Log("Fire Disabled");
        }
        else if(!canFire)
        {
            Debug.Log("Couldnt Fire");
        }
    }

    private void CooldownFire()
    {
        canFire = true;
    }

    private void ReloadingCooldown()
    {
        reloading = false;
        canFire = true;
    }
}

using System.Collections;
using Unity.VisualScripting;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RangedWeapons : MonoBehaviour
{
    private PlayerController player;
    public CameraShake cameraShake;

    [Header("Object Refrences")]
    [SerializeField] private GameObject projectile;

    private Transform firePoint;
    [Header("Meta Attributes")]
    public bool canFire = false;
    public bool holdToAttack = true;
    public bool reloading = false;
    public bool equipped = false;
    public string weaponName;

    [Header("Weapon Stats")]
    [SerializeField] private float projLifespan;
    [SerializeField] private float projVelocity;
    public float reloadCooldown;
    public float rof;
    public int fireCameraShake;


    public int maxDmg;
    public int minDmg;

    [Header("Public Weapon Stats")]

    public int clip;
    public int clipSize;
    public int ammo;
    public int maxAmmo;
    public int knockbackForce;

    public AudioClip[] SFX;
    private AudioSource speaker;

    void Start()
    {
        firePoint = transform.GetChild(0);
        canFire = true;
    }

    void Update()
    {
        if (player)
        {
            if (player.playerWeapons[0] != gameObject)
            {
                equipped = false;
            }
            else
                equipped = true;

            gameObject.GetComponent<SpriteRenderer>().enabled = equipped;
        }
    }

    public void Equip(PlayerController p)
    {
        player = p;
        transform.gameObject.SetActive(true);
        gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        player.currentRangedWeapon = this;
        if (player.GetComponent<PlayerController>().playerWeapons[0] != null)
        {
            for (var i = player.GetComponent<PlayerController>().playerWeapons.Count; i > 0; i--)
            {
                if (player.GetComponent<PlayerController>().playerWeapons[i - 1] != null && i < player.GetComponent<PlayerController>().playerWeapons.Count)
                {
                    player.GetComponent<PlayerController>().playerWeapons[i] = player.GetComponent<PlayerController>().playerWeapons[i - 1];
                    player.GetComponent<PlayerController>().playerWeapons[i - 1] = null;
                }
            }
        }
        player.GetComponent<PlayerController>().playerWeapons[0] = gameObject;
        player.GetComponent<PlayerController>().filledWeaponSlots++;
        transform.SetParent(player.weaponSlot);

        transform.SetPositionAndRotation(player.weaponSlot.position, player.weaponSlot.rotation);
        canFire = true;

        GetComponent<Collider2D>().isTrigger = true;
    }

    public void Unequip()
    {
        player.currentRangedWeapon = null;
        player.GetComponent<PlayerController>().playerWeapons[0] = null;
        for (var i = 1; i < player.GetComponent<PlayerController>().playerWeapons.Count; i++)
        {
            if (player.GetComponent<PlayerController>().playerWeapons[i] != null)
            {
                player.GetComponent<PlayerController>().playerWeapons[i - 1] = player.GetComponent<PlayerController>().playerWeapons[i];
                player.GetComponent<PlayerController>().playerWeapons[i] = null;
            }
        }

        if (player.GetComponent<PlayerController>().playerWeapons[0] != null)
        {
            player.GetComponent<PlayerController>().playerWeapons[0].SetActive(true);
        }
        player.GetComponent<PlayerController>().filledWeaponSlots--;


        GetComponent<Collider2D>().isTrigger = false;


        gameObject.GetComponent<Rigidbody2D>().linearVelocity = new Vector2Int(0, 0);
        gameObject.GetComponent<Rigidbody2D>().angularVelocity = 0f;
        gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Dynamic;
        gameObject.GetComponent<Rigidbody2D>().AddForce(player.transform.up * 5000f);
        transform.SetParent(null);
        player = null;
    }

    public void Reload()
    {
        if (clip >= clipSize)
            return;

        int reloadCount = clipSize - clip;
        gameObject.GetComponent<AudioSource>().clip = SFX[0];
        gameObject.GetComponent<AudioSource>().Play();
        if (ammo < reloadCount)
        {
            clip += ammo;
            ammo = 0;
        }
        else
        {
            clip += reloadCount;
            ammo -= reloadCount;
        }

        reloading = true;
        canFire = false;
        Invoke(nameof(ReloadingCooldown), reloadCooldown);
    }

    public void Fire()
    {
        if (clip > 0 && canFire && !reloading && ammo >= 0)
        {
            GameObject p = Instantiate(projectile, firePoint.position, transform.rotation);
            p.GetComponent<Rigidbody2D>().AddForce(firePoint.transform.up * projVelocity);
            p.GetComponent<BulletDmg>().bulletDmg = (int)Random.Range(player.currentRangedWeapon.minDmg, player.currentRangedWeapon.maxDmg);
            p.GetComponent<BulletDmg>().bulletKnockback = knockbackForce;
            Destroy(p, projLifespan);
            clip--;
            canFire = false;
            //player.attackingAnim = true;
            Invoke(nameof(CooldownFire), rof);
            gameObject.GetComponent<AudioSource>().clip = SFX[1];
            gameObject.GetComponent<AudioSource>().Play();
            cameraShake.intensity = fireCameraShake;
            cameraShake.shakeTimer = 0.2f;
            cameraShake.StartShakeCamera();
        }
    }

    private void CooldownFire()
    {
        if (clip > 0)
            canFire = true;
    }

    private void  ReloadingCooldown()
    {
        reloading = false;
        canFire = true;
    }
}

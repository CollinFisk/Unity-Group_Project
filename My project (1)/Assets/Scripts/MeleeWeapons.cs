using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MeleeWeapons : MonoBehaviour
{
    private PlayerController player;
    private GameObject attackZone;
    public AudioSource attacksound;

    public bool canAttack = false;
    public bool heavyAttack = false;
    public bool equipped = false;
    
    public string weaponName;
    public int maxDmg;
    public int minDmg;
    public float knockbackMult;
    public float knockbackForce;

    public float heavyAttkCharge;
    public float SwingSpeed;
    public float SwingCooldown;
    [SerializeField] private float attackLingeringTime;

    void Start()
    {
        attackZone = transform.GetChild(0).gameObject;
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

        if (heavyAttack == true)
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.darkRed;
            knockbackMult = 2f;
        }
        else
        {
            gameObject.GetComponent<SpriteRenderer>().color = Color.red;
        }

    }

    public void Equip(PlayerController p)
    {
        player = p;
        player.currentMeleeWeapon = this;
        transform.gameObject.SetActive(true);
        if (player.GetComponent<PlayerController>().playerWeapons[0] != null)
        {
            for (var i = player.GetComponent<PlayerController>().playerWeapons.Count; i > 0; i--)
            {
                if (player.GetComponent<PlayerController>().playerWeapons[i-1] != null && i < player.GetComponent<PlayerController>().playerWeapons.Count)
                {
                    player.GetComponent<PlayerController>().playerWeapons[i] = player.GetComponent<PlayerController>().playerWeapons[i - 1];
                    player.GetComponent<PlayerController>().playerWeapons[i - 1] = null;
                }
            }
        }
        player.GetComponent<PlayerController>().playerWeapons[0] = gameObject;
        player.GetComponent<PlayerController>().filledWeaponSlots++;

        //gameObject.GetComponent<Rigidbody2D>().rotation = 0;
        transform.SetPositionAndRotation(player.weaponSlot.position, player.weaponSlot.rotation);
        transform.SetParent(player.weaponSlot);
        canAttack = true;

        GetComponent<Collider2D>().isTrigger = true;
        gameObject.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
    }

    public void Unequip()
    {
        //player.currentMeleeWeapon = null;
        Debug.Log(player.GetComponent<PlayerController>().playerWeapons.Count);
        player.GetComponent<PlayerController>().playerWeapons[0] = null;
        for (var i = 1; i < player.GetComponent<PlayerController>().playerWeapons.Count; i++)
        {
            
            //Debug.Log(i);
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



    public void StartAttack()
    {
        float speed = SwingSpeed;
        if (heavyAttack) { speed = 0; }
        canAttack = false;
        attacksound.Play();
        Invoke(nameof(StopSwing), speed);
    }

    private void StopSwing()
    {
        attackZone.SetActive(true);
        Invoke(nameof(AttackCooldown), attackLingeringTime);
    }
    private void AttackCooldown()
    {
        float cooldown = SwingCooldown;
        if (heavyAttack) { cooldown *= 2f; }
        heavyAttack = false;
        attackZone.SetActive(false);
        Invoke(nameof(ResetCanAttack), cooldown);
    }
    private void ResetCanAttack()
    {
        canAttack = true;
    }
}

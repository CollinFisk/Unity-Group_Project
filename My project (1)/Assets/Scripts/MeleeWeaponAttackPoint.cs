using UnityEngine;

public class MeleeWeaponAttackPoint : MonoBehaviour
{    
    private MeleeWeapons meleeWeapon;

    private void Start()
    {
        meleeWeapon = GetComponentInParent<MeleeWeapons>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        int attackDmg = (int)(Random.Range(meleeWeapon.minDmg, meleeWeapon.maxDmg));
        float knockback = meleeWeapon.knockbackForce;
        if (meleeWeapon.heavyAttack)
        {
            attackDmg *= 2;
            knockback *= meleeWeapon.knockbackMult;
        }
        if (other.gameObject.CompareTag("MeleeEnemy") && other == other.GetComponent<CapsuleCollider2D>())
        {
            other.GetComponent<MeleeEnemy>().enemyHealth -= attackDmg;
            other.GetComponent<MeleeEnemy>().stunned = true;
            other.GetComponent<EnemyNav>().enabled = false;

            other.GetComponent<Rigidbody2D>().AddForce(meleeWeapon.transform.up * knockback);
        }
        if (other.gameObject.CompareTag("RangedEnemy") && other == other.GetComponent<CapsuleCollider2D>())
        {
            other.GetComponent<RangedEnemy>().enemyHealth -= attackDmg;
            other.GetComponent<Rigidbody2D>().AddForce(meleeWeapon.transform.up * knockback);
        }
        if (other.gameObject.CompareTag("Destroyable"))
        {
            if (other.GetComponent<ObjectDestruction>() != null)
            {
                other.GetComponent<ObjectDestruction>().objectHealth -= attackDmg * 2;

                other.GetComponent<Rigidbody2D>().AddForce(meleeWeapon.transform.up * knockback);

                other.GetComponent<ObjectDestruction>().healthbarVisible = true;

                if (other.GetComponent<ObjectDestruction>().healthbarVisible == true)
                {
                    other.GetComponent<ObjectDestruction>().healthbarVisible = false;
                }

                other.GetComponent<ObjectDestruction>().HealthVisible();
            }

            if (other.GetComponent<WallDestroy>() != null)
            {
                other.GetComponent<WallDestroy>().objectHealth -= attackDmg * 2;

                other.GetComponent<Rigidbody2D>().AddForce(meleeWeapon.transform.up * knockback);

                other.GetComponent<WallDestroy>().healthbarVisible = true;

                if (other.GetComponent<WallDestroy>().healthbarVisible == true)
                {
                    other.GetComponent<WallDestroy>().healthbarVisible = false;
                }

                other.GetComponent<WallDestroy>().HealthVisible();
            }
            //Debug.Log(attackDmg);
        }
    }
}

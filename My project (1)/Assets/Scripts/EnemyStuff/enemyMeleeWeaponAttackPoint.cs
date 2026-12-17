using UnityEngine;

public class enemyMeleeWeaponAttackPoint : MonoBehaviour
{
    private EnemyMeleeWeapon weapon;
    private void Start()
    {
        weapon = GetComponentInParent<EnemyMeleeWeapon>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerController>().health -= Random.Range(weapon.minDmg, weapon.maxDmg);
            other.gameObject.GetComponent<PlayerController>().stunned = true;
            other.gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            other.gameObject.GetComponent<Rigidbody2D>().AddForce(transform.up * weapon.knockbackForce);
            gameObject.GetComponentInParent<AudioSource>().clip = weapon.enemy.GetComponent<MeleeEnemy>().SFX[0];
            gameObject.GetComponentInParent<AudioSource>().Play();
        }
        else
        {
            gameObject.GetComponentInParent<AudioSource>().clip = weapon.enemy.GetComponent<MeleeEnemy>().SFX[2];
            gameObject.GetComponentInParent<AudioSource>().Play();
        }
        if (other.gameObject.CompareTag("Destroyable"))
        {
            if (other.GetComponent<ObjectDestruction>() != null)
            {
                other.GetComponent<ObjectDestruction>().objectHealth -= (int)(Random.Range(weapon.minDmg, weapon.maxDmg) * 2);
                other.GetComponent<Rigidbody2D>().AddForce(transform.up * weapon.knockbackForce);

                other.GetComponent<ObjectDestruction>().healthbarVisible = true;

                if (other.GetComponent<ObjectDestruction>().healthbarVisible == true)
                {
                    other.GetComponent<ObjectDestruction>().healthbarVisible = false;
                }

                other.GetComponent<ObjectDestruction>().HealthVisible();
            }
            if (other.GetComponent<WallDestroy>() != null)
            {
                other.GetComponent<WallDestroy>().objectHealth -= (int)(Random.Range(weapon.minDmg, weapon.maxDmg) * 2);

                other.GetComponent<Rigidbody2D>().AddForce(transform.up * weapon.knockbackForce);

                other.GetComponent<WallDestroy>().healthbarVisible = true;

                if (other.GetComponent<WallDestroy>().healthbarVisible == true)
                {
                    other.GetComponent<WallDestroy>().healthbarVisible = false;
                }

                other.GetComponent<WallDestroy>().HealthVisible();
            }
        }
    }
}

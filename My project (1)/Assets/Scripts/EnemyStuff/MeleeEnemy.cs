using UnityEngine;

public class MeleeEnemy : MonoBehaviour
{
    private GameManager gameManager;

    public int enemyHealth;
    [SerializeField] private int enemyMaxHealth;

    public bool stunned;
    public float stunDuration;
    [SerializeField] private GameObject[] potentialDrops;
    [SerializeField] private int maxDrops;
    [SerializeField] private int minDrops = 1;
    public AudioClip[] SFX;
    private AudioSource speaker;

    void Start()
    {
        gameManager = GameObject.Find("gameManager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (stunned)
        {
            Invoke(nameof(Recover), stunDuration);
        }

        if(enemyHealth <= 0)
        {
            Destroy(transform.gameObject);
            DropGoodies(minDrops, maxDrops);
            gameManager.enemyCount--;
            gameObject.GetComponent<AudioSource>().clip = SFX[1];
            gameObject.GetComponent<AudioSource>().Play();

        }
    }


    public void DropGoodies(int dropMin, int dropMax)
    {
        int amtDropped = (int)Random.Range(dropMin, dropMax);
        for (var i = 0; i <= amtDropped; i++)
        {
            GameObject drop;

            int rollType = (int)Random.Range(0f, 100f);
            int rollSize = (int)Random.Range(0f, 100f);

            if (rollType <= 20)
            {
                drop = Instantiate(potentialDrops[2], gameObject.transform.position, gameObject.transform.rotation);
            }
            else if (rollType <= 60)
            {
                drop = Instantiate(potentialDrops[0], gameObject.transform.position, gameObject.transform.rotation);
            }
            else
            {
                drop = Instantiate(potentialDrops[1], gameObject.transform.position, gameObject.transform.rotation);
            }

            if (rollSize <= 20)
            {
                drop.GetComponent<ResourceScript>().dropWorth = (int)(drop.GetComponent<ResourceScript>().dropWorth * 2f);
                drop.transform.localScale *= 2f;
            }
            else if (rollSize <= 70)
            {
                drop.GetComponent<ResourceScript>().dropWorth = (int)(drop.GetComponent<ResourceScript>().dropWorth * 1f);
                drop.transform.localScale *= 1f;
            }
            else
            {
                drop.GetComponent<ResourceScript>().dropWorth = (int)(drop.GetComponent<ResourceScript>().dropWorth * 0.75f);
                drop.transform.localScale *= 0.75f;
            }
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Projectile"))
        {
            Destroy(collision.gameObject);
            enemyHealth--;
        }
    }

    private void Recover()
    {
        stunned = false;
        gameObject.GetComponent<EnemyNav>().enabled = true;
    }
}

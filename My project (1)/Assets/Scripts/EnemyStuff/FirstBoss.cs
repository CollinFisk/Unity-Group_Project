using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

public class FirstBoss : MonoBehaviour
{
    //TV HEAD BOSS
    [Header("References")]
    private Transform player;
    public bool bossStart = false;
    private BoxCollider2D bossCollider;
    public GameObject barrier1;
    public GameObject barrier2;

    [Space]
    [Header("Stats")]
    [SerializeField] private int maxHealth;
    [SerializeField] private int health;
    [SerializeField] private float attackCooldown;
    [SerializeField] private float moveColliderCooldown;

    [Space]
    [Header("Attacks")]
    /*
    [Space]
    [SerializeField] private bool TvAttackEnabled = false;
    [SerializeField] private float TvEnabledTime;
    [SerializeField] private int SpawnedLasersCount;
    [SerializeField] private GameObject laser;
    */
    [Space]
    [SerializeField] private bool summoningEnemies = false;
    [SerializeField] private float summonTime;
    [SerializeField] private int summonCount;
    [SerializeField] private int summonedEnemiesTotal;
    [SerializeField] private GameObject summonedEnemy;

    [Space]
    [SerializeField] private bool TossingJunk = false;
    [SerializeField] private float tossingTime;
    [SerializeField] private int tossJunkCount;
    [SerializeField] private GameObject junkGameObject;
    [SerializeField] private GameObject junkTarget;

    [Space]
    [Header("Meta")]
    [SerializeField] private bool canAttack;
    public bool secondPhase;
    public bool bossDefeated;

    [Header("Phase 2 Values")]
    [SerializeField] private float TvEnabledTimePhase2;
    [SerializeField] private int summonCountPhase2;
    [SerializeField] private float tossingTimePhase2;
    [SerializeField] private float tossJunkCountPhase2;
    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        bossCollider = GetComponent<BoxCollider2D>();
    }
    void Update()
    {
        if (bossStart)
        {
            if (health <= 0)
            {
                bossStart = false;
                Destroy(barrier1);
                Destroy(barrier2);
                Destroy(transform.gameObject);
                //CreateCheckpoint();
            }
            //Check if Boss Started Check if Can Attack, Check What Phase, Choose Attack, Attack

            //Check if Can Attack
            
            if (/*!TvAttackEnabled &&*/ !summoningEnemies && !TossingJunk)
            {
                canAttack = true;
            }
            else
            {
                canAttack = false;
            }
            
            //Check What Phase
            if (health * 4 <= maxHealth * 2 && !secondPhase && canAttack)
            {
                secondPhase = true;
            }

            //Choose Attack
            if (canAttack)
            {
                ChooseAttack();
            }
        }
        else
            canAttack = false;
    }

    private void ChooseAttack()
    {
        int chooseAttack = Random.Range(1, 3);
        /*
        if (chooseAttack == 0)
        {
            if (!TvAttackEnabled)
            {
                StartCoroutine(nameof(TvAttack));
            }
        }
        */
        if (chooseAttack == 1)
        {
            if (!summoningEnemies)
            {
                StartCoroutine(nameof(SummonEnemies));
            }
        }
        if (chooseAttack == 2)
        {
            if (!TossingJunk)
            {
                StartCoroutine(nameof(JunkAttack));
            }
        }
    }

    #region Attacks
    /*
    IEnumerator TvAttack() //Not Fully Working Yet
    {
        TvAttackEnabled = true;
        GameObject[] spawnedLasers = new GameObject[SpawnedLasersCount];
        float[] spawnPositions = { Tvs[1].transform.position.x, Tvs[0].transform.position.x, Tvs[2].transform.position.x };
        Vector3 spawnpos;
        spawnpos.x = spawnPositions[Random.Range(0, spawnPositions.Length)];
        spawnpos.y = transform.position.y -3.6f;
        spawnpos.z = 0f;

        yield return new WaitForSeconds(attackCooldown);
        for (int i = 0; i < SpawnedLasersCount; i++)
        {
            spawnedLasers[i] = Instantiate(laser, spawnpos, transform.rotation);
        }

        for (int i = 0; i < SpawnedLasersCount; i++)
        {
            if (spawnedLasers[i] != null)
            {
                Destroy(spawnedLasers[i], TvEnabledTime);
            }
        }
        TvAttackEnabled = false;
    }
    */
    IEnumerator SummonEnemies() //Works But enemies need to be readjusted
    {
        Vector2 SummonPos;
        SummonPos.x = transform.position.x;
        SummonPos.y = transform.position.y - 3;
        summoningEnemies = true;
        yield return new WaitForSeconds(attackCooldown);
        GameObject.Instantiate(summonedEnemy, SummonPos, transform.rotation);
        yield return new WaitForSeconds(summonTime);
        summoningEnemies = false;
    }

    IEnumerator JunkAttack() //Works
    {
        summoningEnemies = true;
        float choosePositionX = player.position.x + Random.Range(-2f, 2f);
        float choosePositionY = player.position.y + Random.Range(-2f, 2f);
        Vector3 chosenPosition;
        chosenPosition.x = choosePositionX;
        chosenPosition.y = choosePositionY;
        chosenPosition.z = 0;

        yield return new WaitForSeconds(attackCooldown);

        GameObject summonedTarget = GameObject.Instantiate(junkTarget, player.position, transform.rotation);
        yield return new WaitForSeconds(attackCooldown);
        GameObject summonedJunk = GameObject.Instantiate(junkGameObject, summonedTarget.transform.position, transform.rotation);
        Destroy(summonedTarget);
        yield return new WaitForSeconds(summonTime);
        Destroy(summonedJunk);
        summoningEnemies = false;
    }
    #endregion
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Projectile"))
        {
            health -= collision.gameObject.GetComponent<BulletDmg>().bulletDmg;
        }
    }
}

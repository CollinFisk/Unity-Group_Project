using UnityEngine;

public class StartBoss : MonoBehaviour
{
    public FirstBoss boss;
    public GameObject Barrier1;
    public GameObject Barrier2;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            boss.bossStart = true;
            Barrier1.SetActive(true);
            Barrier2.SetActive(true);
        }
    }

}

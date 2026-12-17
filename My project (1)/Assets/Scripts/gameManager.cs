using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using Slider = UnityEngine.UI.Slider;

public class GameManager : MonoBehaviour
{
    private PlayerController player;

    [Header("UI Menus")]
    [SerializeField] private GameObject[] menus;
    [SerializeField] private GameObject currentMenu;
    
    [Header("TextBoxes/Sliders")]
    [SerializeField] private TextMeshProUGUI clipText;
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI weaponText;
    [SerializeField] private TextMeshProUGUI pickupObjText;
    [SerializeField] private TextMeshProUGUI pausedText;
    [SerializeField] private TextMeshProUGUI gameOverText;

    [SerializeField] private TextMeshProUGUI ResourceTextWood;
    [SerializeField] private TextMeshProUGUI ResourceTextComponents;
    [SerializeField] private TextMeshProUGUI ResourceTextMetal;
    [SerializeField] private TextMeshProUGUI ResourceTextTotalResources;

    [SerializeField] private Slider healthBar;

    [Header("Meta/Values")]
    public bool menuOpen = false;
    public bool paused = false;
    public bool gameOver = false;
    public bool menuGameOver = false;
    public int enemyCount = 0;
    public int startEnemyCount = 0;
    public int enemiesKilled = 0;
    void Start()
    {
        if (GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>() != null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
            healthBar = GameObject.Find("healthBar").GetComponent<Slider>();
            clipText = GameObject.Find("clipText").GetComponent<TextMeshProUGUI>();
            ammoText = GameObject.Find("ammoText").GetComponent<TextMeshProUGUI>();
            weaponText = GameObject.Find("weaponName").GetComponent<TextMeshProUGUI>();
            pickupObjText = GameObject.Find("PickupObjText").GetComponent<TextMeshProUGUI>();
            pausedText = GameObject.Find("pausedText").GetComponent<TextMeshProUGUI>();
            gameOverText = GameObject.Find("gameOverText").GetComponent<TextMeshProUGUI>();
            startEnemyCount = GameObject.FindGameObjectsWithTag("MeleeEnemy").Length + GameObject.FindGameObjectsWithTag("RangedEnemy").Length;
            enemyCount = startEnemyCount;
            ResourceTextComponents = GameObject.Find("ComponentsText").GetComponent<TextMeshProUGUI>();
            ResourceTextMetal = GameObject.Find("MetalText").GetComponent<TextMeshProUGUI>();
            ResourceTextWood = GameObject.Find("WoodText").GetComponent<TextMeshProUGUI>();
            ResourceTextTotalResources = GameObject.Find("TotalResourcesText").GetComponent<TextMeshProUGUI>();
        }
        //Clears all the menus off the screen incase some are active.
        for (var i = 0; i < menus.Length; i++)
        {
            menus[i].SetActive(false);
        }
    }
    void Update()
    {
        if (player)
        {
            ResourceTextComponents.text = $"Components: {player.components}";
            ResourceTextMetal.text = $"Metal: {player.metal}";
            ResourceTextWood.text = $"Wood: {player.wood}";
            ResourceTextTotalResources.text = $"Total Resources: {player.totalResources} / {player.maxResources}";
            if (!gameOver)
            {
                healthBar.value = player.health;
                if (player.currentMeleeWeapon)
                {
                    clipText.text = " ";
                    weaponText.text = player.currentMeleeWeapon.weaponName;
                }
                if (player.currentRangedWeapon)
                {
                    clipText.text = "Clip: " + player.currentRangedWeapon.clip + "/" + player.currentRangedWeapon.clipSize;
                    ammoText.text = "Ammo: " + player.currentRangedWeapon.ammo + "/" + player.currentRangedWeapon.maxAmmo;
                    weaponText.text = player.currentRangedWeapon.weaponName;
                }
                else
                {
                    weaponText.text = " ";
                    clipText.text = " ";
                    ammoText.text = " ";
                }
                if (player.pickupObj != null)
                {
                    pickupObjText.text = player.pickupObj.name;
                }
                else
                    pickupObjText.text = " ";
            }
            if (paused)
            {
                GameObject.Find("PauseMenu").SetActive(true);
                pausedText.text = "Paused";
            }
            else
                pausedText.text = " ";
            if (gameOver)
            {
                if (!menuGameOver)
                {
                    gameOverText.text = "GAME OVER";
                    OpenMenu(1);
                    menuGameOver = true;
                }
            }
            else
            {
                gameOverText.text = " ";
            }
            if (player.health <= 0)
            {
                gameOver = true;
                Time.timeScale = 0;
            }
            else if (player.health > 0 && !paused)
            {
                Time.timeScale = 1;
                gameOver = false;
            }
            enemiesKilled = startEnemyCount - enemyCount;
        }
    }
    public void Pause()
    {
        if (!gameOver && currentMenu == null || currentMenu == menus[0])
        {
            paused = !paused;
            OpenMenu(0);
            if (paused)
            {
                Time.timeScale = 0;
            }
            else
            {
                Time.timeScale = 1;
                for (var i = 0; i < menus.Length; i++)
                {
                    menus[i].SetActive(false);
                }
            }
        }
    }
    public void Inventory()
    {
        if (!gameOver && currentMenu == null || currentMenu == menus[6])
        {
            OpenMenu(6);
        }
    }
    public void LoadLevel(int levelID)
    {
        if (levelID > SceneManager.sceneCountInBuildSettings)
            Debug.Log("Level ID is too high: " + levelID);
        else
            SceneManager.LoadScene(levelID);
    }
    public void LoadNextLevel()
    {
        LoadLevel(SceneManager.GetActiveScene().buildIndex + 1);
    }
    public void MainMenu()
    {
        LoadLevel(0);
    }
    public void OpenMenu(int menuOpening)
    {
        //menuOpen = !menuOpen;
        if (currentMenu == null)
        {
            currentMenu = menus[menuOpening];
            currentMenu.SetActive(true);
        }
        else if(currentMenu != null && currentMenu != menus[menuOpening])
        {
            currentMenu.SetActive(false);
            currentMenu = menus[menuOpening];
            currentMenu.SetActive(true);
        }
        else
        {
            menus[menuOpening].SetActive(false);
            currentMenu = null;
        }
    }
    public void ReturnToBase()
    {
        gameOver = false;
        player.transform.position = new Vector3 (43, 63, 0);
        player.health = player.maxHealth;
        player.DroppedResources = false;
    }
    public void Quit()
    {
        Application.Quit();
    }
}
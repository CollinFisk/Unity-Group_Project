using NUnit.Framework.Constraints;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;


public enum PlayerMoveStates
{
    FullStunned,
    CanMove,
    CannotMove
}
public enum PlayerActionStates
{
    Blocking,
    Attacking,
    ChargingHeavyAttack,
    Idle
}

[RequireComponent(typeof(Rigidbody2D))]

[RequireComponent(typeof(PlayerInput))]
public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public int health = 5;
    public int maxHealth = 5;
    public float speed = 5f;
    public int maxWeapons = 2;


    [Header("Meta")]
    public int lostHealthCheck;
    public int filledWeaponSlots = 0;
    public bool blocking = false;
    public bool stunned = false;
    public float stunDuration;
    [SerializeField] private bool attacking = false;
    [SerializeField] private GameObject[] ResourceDrops; //0 Metal //1 Components //2 Wood
    public AudioClip[] SFX;
    private AudioSource speaker;

    [Header("References")]
    public MeleeWeapons currentMeleeWeapon;
    public RangedWeapons currentRangedWeapon;
    public List<GameObject> playerWeapons;
    public Interactions interactions;
    public Transform weaponSlot;
    public Transform interactObject;
    public GameObject pickupObj;
    public GameObject gameManager;
    public CameraShake cameraShake;
    public FirstBoss firstBoss;

    private Rigidbody2D rb;
    private PlayerInput inputComponent;
    private Vector2 moveInput = Vector2.zero;

    private InputAction moveAction;
    private InputAction interactAction;
    private InputAction attackAction;
    private InputAction reloadAction;
    private InputAction dropAction;
    private InputAction equipNextWeaponAction;
    private InputAction blockAction;

    [Header("Resources")]
    public int wood;
    public int metal;
    public int components;
    public int totalResources;
    public int maxResources;
    public int storedWood;
    public int storedMetal;
    public int storedComponents;
    void Start()
    {
        if (weaponSlot == null) weaponSlot = transform.GetChild(0);
        gameManager = GameObject.Find("gameManager");
        interactObject = GameObject.Find("PlayerInteractor").transform;
        interactions = interactObject.GetComponent<Interactions>();
        rb = GetComponent<Rigidbody2D>();
        inputComponent = GetComponent<PlayerInput>();
        lostHealthCheck = maxHealth;
        for (int i = 0; i < maxWeapons; i++)
        {
            playerWeapons.Add(null);
        }
    }
    private void OnEnable()
    {
        if (inputComponent != null && inputComponent.actions != null)
        {
            moveAction = inputComponent.actions.FindAction("Move");
            interactAction = inputComponent.actions.FindAction("Interact");
            attackAction = inputComponent.actions.FindAction("Attack");
            reloadAction = inputComponent.actions.FindAction("Reload");
            dropAction = inputComponent.actions.FindAction("Drop");
            equipNextWeaponAction = inputComponent.actions.FindAction("equipNextWeapon");
            blockAction = inputComponent.actions.FindAction("Block");
            if (moveAction != null) { moveAction.performed += Move; moveAction.canceled += Move; }
            if (interactAction != null) interactAction.performed += Interact;
            if (attackAction != null) { attackAction.performed += Attack; attackAction.canceled += Attack; }
            if (reloadAction != null) reloadAction.performed += Reload;
            if (dropAction != null) dropAction.performed += Drop;
            if (equipNextWeaponAction != null) equipNextWeaponAction.performed += EquipNextWeapon;
            if (blockAction != null) { blockAction.performed += Block; blockAction.canceled += Block; }
        }
    }
    private void OnDisable()
    {
        if (moveAction != null) { moveAction.performed -= Move; moveAction.canceled -= Move; }
        if (interactAction != null) interactAction.performed -= Interact;
        if (attackAction != null) { attackAction.performed -= Attack; attackAction.canceled -= Attack; }
        if (reloadAction != null) reloadAction.performed -= Reload;
        if (dropAction != null) dropAction.performed -= Drop;
        if (equipNextWeaponAction != null) equipNextWeaponAction.performed -= EquipNextWeapon;
        if (blockAction != null) { blockAction.performed -= Block; blockAction.canceled -= Block; }

    }
    public PlayerMoveStates CurrentMoveState { get; private set; } = PlayerMoveStates.CanMove;

    public int moveStates;
    public void UpdateMoveState()
    {
        switch (moveStates)
        {
            case 0:
                CurrentMoveState = PlayerMoveStates.CanMove;
                break;
            case 1:
                CurrentMoveState = PlayerMoveStates.CannotMove;
                break;
            case 2:
                CurrentMoveState = PlayerMoveStates.FullStunned;
                break;
        }
    }
    public PlayerActionStates CurrentActionState { get; private set; } = PlayerActionStates.Idle;

    public int actionStates;
    public void UpdateActionState()
    {
        switch (actionStates)
        {
            case 0:
                CurrentActionState = PlayerActionStates.Idle;
                break;
            case 1:
                CurrentActionState = PlayerActionStates.Attacking;
                break;
            case 2:
                CurrentActionState = PlayerActionStates.Blocking;
                break;
            case 3:
                CurrentActionState = PlayerActionStates.ChargingHeavyAttack;
                break;
        }
    }
    void FixedUpdate()
    {
        if (CurrentMoveState == PlayerMoveStates.CanMove)
        {
            rb.linearVelocity = moveInput * speed;
        }
        else if (CurrentMoveState == PlayerMoveStates.CannotMove || CurrentMoveState == PlayerMoveStates.FullStunned)
        {
            moveInput = Vector2.zero;
        }
    }
    public bool DroppedResources;
    void Update()
    {
        //Health Check, State Check, 
        if (health <= 0 && !DroppedResources)
        {
            DropResources();
            DroppedResources = true;
        }
        if (lostHealthCheck > health)
        {
            cameraShake.intensity = 3;
            cameraShake.shakeTimer = 0.25f;
            cameraShake.StartShakeCamera();
            gameObject.GetComponent<AudioSource>().clip = SFX[0];
            gameObject.GetComponent<AudioSource>().Play();
            lostHealthCheck--;
        }
        if (stunned)
        {
            Invoke(nameof(RecoverStun), stunDuration);
            CurrentMoveState = PlayerMoveStates.CannotMove;
        }
        if (CurrentMoveState != PlayerMoveStates.FullStunned)
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = transform.position.z;
            Vector2 lookDir = mousePos - transform.position;
            rb.MoveRotation(Mathf.Atan2(lookDir.y, lookDir.x) * Mathf.Rad2Deg - 90f);
            totalResources = wood + metal + components; //When adding new resources add them to this
            interactObject.SetPositionAndRotation(transform.position, transform.rotation);
        }
        if (playerWeapons[0] != null)
        {
            Transform activeWeapon = playerWeapons[0].transform;
            activeWeapon.gameObject.SetActive(true);
            //Debug.Log(activeWeapon.gameObject);
            if (activeWeapon.CompareTag("MeleeWeapon"))
            {
                currentMeleeWeapon = activeWeapon.GetComponent<MeleeWeapons>();
                currentRangedWeapon = null;
                if (currentMeleeWeapon != null && currentMeleeWeapon.heavyAttack && Input.GetMouseButtonUp(0))
                {
                    currentMeleeWeapon.StartAttack();
                }
                return;
            }
            else if (activeWeapon.CompareTag("RangedWeapon"))
            {
                currentRangedWeapon = activeWeapon.GetComponent<RangedWeapons>();
                currentMeleeWeapon = null;
                if (currentRangedWeapon != null && currentRangedWeapon.holdToAttack && attacking)
                {
                    currentRangedWeapon.Fire();
                }
                return;
            }
        }
        else
        {
            currentMeleeWeapon = null;
            currentRangedWeapon = null;
        }
    }
    private void EquipNextWeapon(InputAction.CallbackContext context)
    {
        if (context.canceled && playerWeapons[0])
        {
            GameObject temp = playerWeapons[0];
            playerWeapons[0] = null;
            for (var i = 1; i < playerWeapons.Count; i++)
            {
                if (playerWeapons[i] != null)
                {
                    playerWeapons[i - 1] = playerWeapons[i];
                    playerWeapons[i] = null;
                }
            }
            playerWeapons[filledWeaponSlots - 1] = temp;
        }
    }
    private void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
    private void Interact(InputAction.CallbackContext context)
    {
        if (context.started)
        {
            if (pickupObj != null && interactions.canInteract)
            {
                if (pickupObj.CompareTag("MeleeWeapon") && playerWeapons.Last() == null)
                {
                    if (pickupObj.TryGetComponent<MeleeWeapons>(out var script)) script.Equip(this);
                }
                else if (pickupObj.CompareTag("RangedWeapon"))
                {
                    if (pickupObj.TryGetComponent<RangedWeapons>(out var script)) script.Equip(this);
                }
                else if (pickupObj.CompareTag("Health"))
                {
                    Destroy(pickupObj);
                    health = maxHealth;
                }
                else if (pickupObj.CompareTag("Shop"))
                {
                    if (pickupObj.TryGetComponent<ShopTemplate>(out var script))
                    {
                        gameManager.GetComponent<GameManager>().OpenMenu(script.menuIndex);
                        if (!gameManager.GetComponent<GameManager>().menuOpen && script.openTab != null && script.itemOpen != null)
                        {
                            script.openTab.SetActive(false);
                            script.itemOpen = null;
                            script.openTab = null;
                            script.infoActive = false;
                            script.infoPanel.SetActive(script.infoActive);
                        }
                    }
                }
                else if (pickupObj.CompareTag("Teleporter") && context.started)
                {
                    if (pickupObj.TryGetComponent<Teleporter>(out var script))
                    {
                        script.Teleport();
                    }
                }
                else if (pickupObj.CompareTag("Container") && context.started)
                {
                    storedWood += wood;
                    wood = 0;
                    storedMetal += metal;
                    metal = 0;
                    storedComponents += components;
                    components = 0;
                }
                pickupObj = null;
                interactions.canInteract = false;
            }
        }
    }
    private void Drop(InputAction.CallbackContext context)
    {
        if (currentMeleeWeapon && context.performed)
        {
            currentMeleeWeapon.Unequip();
        }
        if (currentRangedWeapon && context.performed)
        {
            currentRangedWeapon.Unequip();
        }
    }
    private void DropResources()
    {
        if (metal > 0)
        {
            GameObject ResourceCrateMetal = Instantiate(ResourceDrops[0]);
            ResourceCrateMetal.transform.GetChild(1).GetComponent<ResourceScript>().givesMetal = true;
            ResourceCrateMetal.transform.GetChild(1).GetComponent<ResourceScript>().dropWorth = metal;
        }
        if (components > 0)
        {
            GameObject ResourceCrateComponents = Instantiate(ResourceDrops[1]);
            ResourceCrateComponents.transform.GetChild(1).GetComponent<ResourceScript>().givesComponents = true;
            ResourceCrateComponents.transform.GetChild(1).GetComponent<ResourceScript>().dropWorth = components;
        }
        if (wood > 0)
        {
            GameObject ResourceCrateWood = Instantiate(ResourceDrops[2]);
            ResourceCrateWood.transform.GetChild(1).GetComponent<ResourceScript>().givesWood = true;
            ResourceCrateWood.transform.GetChild(1).GetComponent<ResourceScript>().dropWorth = wood;
        }
        metal = 0;
        components = 0;
        wood = 0;
    }
    private void Attack(InputAction.CallbackContext context)
    {
        if (CurrentActionState != PlayerActionStates.Attacking || CurrentActionState != PlayerActionStates.Blocking)
        {
            if (currentRangedWeapon)
            {
                if (currentRangedWeapon.holdToAttack)
                    attacking = context.ReadValueAsButton();
                else if (context.performed)
                    currentRangedWeapon.Fire();
            }
            else if (currentMeleeWeapon && currentMeleeWeapon.canAttack)
            {
                context.action.ApplyParameterOverride("hold:duration", currentMeleeWeapon.heavyAttkCharge);
                if (context.performed)
                {
                    currentMeleeWeapon.heavyAttack = true;
                }
                else if (context.canceled)
                {
                    currentMeleeWeapon.StartAttack();
                }
            }
            CurrentActionState = PlayerActionStates.Attacking;
        }
    }
    private void RecoverStun()
    {
        CurrentMoveState = PlayerMoveStates.CanMove;
        stunned = false;
    }
    private void RecoverAttack()
    {
        stunned = false;
    }
    private void Reload(InputAction.CallbackContext context)
    {
        if (currentRangedWeapon && !currentRangedWeapon.reloading)
        {
            currentRangedWeapon.Reload();
        }
    }
    private void Block(InputAction.CallbackContext context)
    {
        if (currentMeleeWeapon && context.started)
        {
            blocking = true;
        }
        else if (currentMeleeWeapon && context.canceled)
        {
            blocking = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyAttackZone"))
        {
            health--;
        }
        if (collision.gameObject.CompareTag("Projectile"))
        {
            health--;
        }
        if (collision.gameObject.CompareTag("Health") && health < maxHealth)
        {
            health = maxHealth;
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Ammo") && collision.gameObject.GetComponent<ResourceScript>().givesAmmo && currentRangedWeapon && currentRangedWeapon.ammo < currentRangedWeapon.maxAmmo)
        {
            currentRangedWeapon.ammo += collision.gameObject.GetComponent<ResourceScript>().dropWorth;
            if (currentRangedWeapon.ammo > currentRangedWeapon.maxAmmo)
            {
                currentRangedWeapon.ammo = currentRangedWeapon.maxAmmo;
            }
            Destroy(collision.gameObject);
        }
        if (collision.gameObject.CompareTag("Resource") && totalResources < maxResources)
        {
            if (totalResources < maxResources)
            {
                if (collision.gameObject.GetComponent<ResourceScript>().givesWood)
                {
                    wood = +collision.gameObject.GetComponent<ResourceScript>().dropWorth;
                    Destroy(collision.gameObject);
                }
                if (collision.gameObject.GetComponent<ResourceScript>().givesComponents)
                {
                    components += collision.gameObject.GetComponent<ResourceScript>().dropWorth;
                    Destroy(collision.gameObject);
                }
                if (collision.gameObject.GetComponent<ResourceScript>().givesMetal)
                {
                    metal += collision.gameObject.GetComponent<ResourceScript>().dropWorth;
                    Destroy(collision.gameObject);
                }
            }
        }
    }
}

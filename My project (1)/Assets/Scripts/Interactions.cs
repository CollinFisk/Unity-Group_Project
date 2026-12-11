using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Interactions : MonoBehaviour
{
    public PlayerController player;
    public GameObject interactObj;
    public bool canInteract = false;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>();
    }
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Ammo") || other.CompareTag("Shop") || other.CompareTag("Teleporter") || other.CompareTag("Container"))
        {
            canInteract = true;
            player.pickupObj = other.gameObject;
            interactObj = other.gameObject;
        }
        else if (other.CompareTag("Health"))
        {
            player.pickupObj = other.gameObject;
            interactObj = other.gameObject;

            if (player.health < player.maxHealth)
            {
                canInteract = true;
            }
            else
            {
                canInteract = false;
            }
        }

        if (!other.gameObject.transform.IsChildOf(player.transform))
        {
            if (other.CompareTag("MeleeWeapon"))
            {
                if (other.gameObject.transform.IsChildOf(player.transform))
                {
                    player.pickupObj = null;
                    interactObj = null;
                }
                else
                {
                    canInteract = true;
                    player.pickupObj = other.gameObject;
                    interactObj = other.gameObject;
                }
                    
            }
        
            if (other.CompareTag("RangedWeapon"))
            {
                if (other.gameObject.transform.IsChildOf(player.transform))
                {
                    player.pickupObj = null;
                    interactObj = null;
                }
                else
                {
                    canInteract = true;
                    player.pickupObj = other.gameObject;
                    interactObj = other.gameObject;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Container") || other.CompareTag("Teleporter") || other.CompareTag( "MeleeWeapon") || other.CompareTag( "RangedWeapon") || other.CompareTag( "Ammo") || other.CompareTag( "Health") || other.CompareTag("Shop"))
        {
            canInteract = false;
            player.pickupObj = null;
            interactObj = null;
        }
    }
}
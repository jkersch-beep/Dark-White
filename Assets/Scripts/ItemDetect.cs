using System.Collections;
using UnityEngine;

public class ItemDetect : MonoBehaviour
{

    // Attatch the TP to the activateTP thing in the script attatched to the prefab
    // Change the tag in the script attatched to the prefab if it is not a box
    [SerializeField] private string detectItem = "Box";
    // All of these are pretty much optional!
    [SerializeField] private GameObject activateTP;
    [SerializeField] private GameObject spawnSprite;
    [SerializeField] private Dialogue dialogue;
    [SerializeField] private bool preventRespawn = false;
    [SerializeField] private string itemIDRequired = "";
    [SerializeField] private string saveID = "";
    [SerializeField] private bool giveItem = false;
    [SerializeField] private string giveItemID = "";
    private bool tileUsed = false;
    private bool spriteSpawned = false;
    private bool dialoguePlayed = false;
    private bool RequiresKey => !string.IsNullOrWhiteSpace(itemIDRequired);
    private bool HasKey => !RequiresKey || PlayerInventory.HasItem(itemIDRequired);
    private string RespawnSaveKey => string.IsNullOrWhiteSpace(saveID) ? "ItemDetect_" + gameObject.scene.name + "_" + gameObject.name : "ItemDetect_" + saveID;


    // TP starts hidden
    private void Start()
    {
        if (activateTP != null)
        {
            activateTP.SetActive(false);
        }
        if (spawnSprite != null)
        {
            spawnSprite.SetActive(false);
        }

        if (preventRespawn && PlayerPrefs.GetInt(RespawnSaveKey, 0) == 1)
        {
            spriteSpawned = true;
            gameObject.SetActive(false);
        }
        else if (spawnSprite != null && PlayerPrefs.GetInt(RespawnSaveKey, 0) == 1)
        {
            spawnSprite.SetActive(true);
            spriteSpawned = true;
        }
    }
    
    // TP shows after the box collides with the yellow tile (or whatever we attatch this script to)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag(detectItem) || !HasKey)
        {
            return;
        }

        if (collision.gameObject.tag == detectItem && activateTP != null)
        {
            activateTP.SetActive(true);
        }

        if (spawnSprite != null && !spriteSpawned)
        {
            spriteSpawned = true;
            spawnSprite.SetActive(true);
            PlayerPrefs.SetInt(RespawnSaveKey, 1);
            PlayerPrefs.Save();

            if (dialogue != null && !dialoguePlayed)
            {
                dialoguePlayed = true;
                dialogue.ActivateDialogue();
            }
        }

        if (giveItem == true && giveItemID != null)
        {
            PlayerInventory.AddItem(giveItemID);
        }

        tileUsed = true;
    }

    // TP is gone if box is moved off
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (preventRespawn && tileUsed)
        {
            gameObject.SetActive(false);
        }

        if(collision.gameObject.tag == detectItem && activateTP != null)
        {
            activateTP.SetActive(false);
        }
    }
}
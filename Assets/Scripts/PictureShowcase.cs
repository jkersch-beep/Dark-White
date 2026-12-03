using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PictureShowcase : MonoBehaviour
{
    [SerializeField] private GameObject InteractUI;
    [SerializeField] private Image pictureSpot;
    [SerializeField] private Sprite picture;
    [SerializeField] private Collider2D interactionCollider;

    private static PictureShowcase objectInRange;
    private bool pictureShown = false;

    private void Start()
    {
        InteractUI.SetActive(false);
        pictureSpot.gameObject.SetActive(false);
        pictureShown = false;
    }

    // Detect when the player enters the interaction collider. Pop up with the message to unlock and allow image viewing.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            objectInRange = this;
            InteractUI.SetActive(true);
        }
    }

    // Detect if the player leaves the collision area.
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (objectInRange == this)
            {
                objectInRange = null;
                InteractUI.SetActive(false);
                pictureShown = false;
                pictureSpot.gameObject.SetActive(false);
            }
        }
    }

    // Check if you are in range pull up the picture when called.
    public static void TryInteractingWithObject()
    {
        if (objectInRange != null)
        {
            objectInRange.TogglePicture();
        }
    }

    private void TogglePicture()
    {
        pictureShown = !pictureShown;
        if (pictureShown)
        {
            pictureSpot.sprite = picture;
            InteractUI.SetActive(false);
        }
        else
        {
            InteractUI.SetActive(true);
        }
        pictureSpot.gameObject.SetActive(pictureShown);
    }
}

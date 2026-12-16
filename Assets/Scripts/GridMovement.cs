using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
public class GridMovement : MonoBehaviour
{
    // time the movement takes (can change if we want)
    [SerializeField] private float moveDuration = 0.1f;
    // grid size, change if needed
    [SerializeField] private float gridSize = 1f;
    private bool isMoving = false;
    public static bool StopMovement {get; set;}
    public Animator animator;
    public AudioSource audioSource;

    void Update()
    {
        var keyboard = Keyboard.current;
        // this is the player movement
        if (!isMoving && !StopMovement)
        {
            // set up currently for keyboard only, can add controller if we want
            if (keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
            {
                StartCoroutine(Move(Vector2.up));

                audioSource.Play();
            }
            else if (keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame)
            {
                StartCoroutine(Move(Vector2.down));
                
                audioSource.Play();
            }
            else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
            {
                StartCoroutine(Move(Vector2.left));
                
                audioSource.Play();
            }
            else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
            {
                StartCoroutine(Move(Vector2.right));
                
                audioSource.Play();
            }

            animator.SetBool("Walk Right", keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame);
            animator.SetBool("Walk Left", keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame);
            animator.SetBool("Walk Down", keyboard.sKey.wasPressedThisFrame || keyboard.downArrowKey.wasPressedThisFrame);

        }

        //exit game button
        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }

        // keybind to reset the scene, we can add additional keybinds here if we want
        if (keyboard.leftCtrlKey.wasPressedThisFrame)
        {
            // clears the saved positions before the scene 
            PositionSaver[] savers = FindObjectsByType<PositionSaver>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (PositionSaver saver in savers)
            {
                saver.gameObject.SetActive(true);
                saver.ClearSaves();
            }

            Hole[] holes = FindObjectsByType<Hole>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (Hole hole in holes)
            {
                hole.gameObject.SetActive(true);
                hole.ClearHoleCount();
            }
            SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
        }

        // keybind for interactions
        if (keyboard.eKey.wasPressedThisFrame && !StopMovement)
        {
            LockedDoor.TryInteractingWithObject();
            ItemSceneLoad.TryInteractingWithObject();
            PictureShowcase.TryInteractingWithObject();
        }

        //use these to clear player prefs (specifically for keys)
       // if (keyboard.rKey.wasPressedThisFrame)
       // {
       //     PlayerPrefs.DeleteAll();
       //     PlayerPrefs.Save();
       // }
    }

    // this is for the actual grid movement
    private IEnumerator Move(Vector2 direction)
    {

        // check for current location and destination
        Vector2 startPosition = transform.position;
        Vector2 endPosition = startPosition + (direction * gridSize);

        // checks if player is open to move or if something is in the way
        // ENSURE PLAYER AND OBJECTS HAVE COLLIDERS.
        Collider2D[] hits = Physics2D.OverlapCircleAll(endPosition, 0.2f);

        Hole targetHole = null;
        PushableBox targetBox = null;
        bool hasSolidObstacle = false;

        foreach (var hit in hits)
        {
            if (hit == null)
            {
                continue;
            }

            Hole hole = hit.GetComponent<Hole>();
            if (hole != null && !hole.IsFilled)
            {
                targetHole = hole;
            }

            PushableBox box = hit.GetComponent<PushableBox>();
            if (box != null)
            {
                targetBox = box;
            }
            else if (!hit.isTrigger && targetHole == null)
            {
                hasSolidObstacle = true;
            }
        }

        if (hasSolidObstacle)
        {
            yield break;
        }

        if (targetHole != null)
        {
            yield break;
        }

        if (targetBox != null)
        {
            //Checking if the box push is successful.
            bool succPush = targetBox.TryPush(direction);
            if (!succPush)
            {
                yield break;
            }

            // Play the animation once the push is successful
            animator.SetBool("Push Left", direction.x < 0);
            animator.SetBool("Push Right", direction.x > 0);
        }

        // make sure to keep this AFTER the wall/box check
        isMoving = true;

        // the actual movement happening
        float elapsedTime = 0;
        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            float percent = elapsedTime / moveDuration;
            transform.position = Vector2.Lerp(startPosition, endPosition, percent);
            yield return null;
        }

        // here to ensure movement was to the right spot
        transform.position = endPosition;
        // stopping the animation after the push is completed
        animator.SetBool("Push Left", false);
        animator.SetBool("Push Right", false);

        // keep at the end
        isMoving = false;
    }
}
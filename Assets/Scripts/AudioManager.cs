using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Audio;
using Unity.VisualScripting;

public class AudioManager : MonoBehaviour
{
    // Add scenes that music should continue to play in
    public List<string> sceneNames;

    // Makes it so you can reuse script with different audio
    public string instanceName;

  // public AudioSource audioSource;

  // private void Update()
  //{
  //    var keyboard = Keyboard.current;

  //      if (keyboard.leftCtrlKey.wasPressedThisFrame)
  //      {
 //           audioSource.Play();
  //      }
 //   }

    private void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        // subscribe to the scene load callback
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Deletes any overlapping audio to make sure there is no echoing tracks
        CheckForDuplicateInstances();

        // Checks to see if the audio is in the list to delete or not
        CheckIfSceneInList();
    }

    void CheckForDuplicateInstances()
    {
        // cache all objects containing this component
        AudioManager[] collection = FindObjectsOfType<AudioManager>();

        // iterate through the objects with this component, deleting those with matching identifiers
        foreach (AudioManager obj in collection)
        {
            if (obj != this) // avoid deleting the object running this check
            {
                if (obj.instanceName == instanceName)
                {
                    Debug.Log("Duplicate object in loaded scene, deleting now...");
                    DestroyImmediate(obj.gameObject);
                }
            }
        }
    }

    void CheckIfSceneInList()
    {
        // check what scene we are in and compare it to the list of strings 
        string currentScene = SceneManager.GetActiveScene().name;

        if (sceneNames.Contains(currentScene))
        {
            // keep the object alive 
        }
        else
        {
            // unsubscribe to the scene load callback
            SceneManager.sceneLoaded -= OnSceneLoaded;

            DestroyImmediate(this.gameObject);
        }
    }


}

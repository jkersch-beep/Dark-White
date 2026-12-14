using System.Collections;
using UnityEngine;

public class SceneLoadDialogue : MonoBehaviour
{
    [SerializeField] private Dialogue dialogue;
    [SerializeField] private string playerPrefsKey = "DialogueSeen";

    //Check if the dialogue has been played on scene load
    private IEnumerator Start()
    {
        if (PlayerPrefs.GetInt(playerPrefsKey, 0) == 1)
        {
            yield break;
        }

        //Waiting to call the dialogue (it wasnt loading withoiut this)
        yield return null;
        yield return null;
        yield return null;
        yield return null;

        //Update if dialouge has been played and run it
        PlayerPrefs.SetInt(playerPrefsKey, 1);
        PlayerPrefs.Save();
        dialogue.ActivateDialogue();
    }
}

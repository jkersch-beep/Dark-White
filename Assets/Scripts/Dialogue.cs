using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponent;
    public string[] lines;
    public float textSpeed = .04f;
    private int index;
    public Image portraitImageUI;
    public Image fullScreenUI;
    public Image QuinnPortraitUI;
    public GameObject background;
    public Sprite[] portraits;
    public Sprite[] quinnportraits;
    public Sprite[] fullportraits;
    public bool[] fullScreen;
    public bool[] toggleCredits;
    public bool[] toggleAudio;
    public bool[] toggleMenu;
    [SerializeField] AudioSource audioSource;
    [SerializeField] private bool ToggleFollowUpDialogue = false;
    [SerializeField] private Dialogue FollowUpDialogue;

    void Start()
    {
        textComponent.text = string.Empty;
        background.SetActive(false);
        gameObject.SetActive(false);
    }

    public void ActivateDialogue()
    {
        gameObject.SetActive(true);
        GridMovement.StopMovement = true;
        StartDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard.eKey.wasPressedThisFrame)
        {

            bool isFull = (fullScreen != null && index < fullScreen.Length && fullScreen[index]);
            bool isAudio = (toggleAudio != null && index < toggleAudio.Length && toggleAudio[index]);
            bool isCredits = (toggleCredits != null && index < toggleCredits.Length && toggleCredits[index]);
            bool isMenu = (toggleMenu != null && index < toggleMenu.Length && toggleMenu[index]);
            if (textComponent.text == lines[index])
            {
                NextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }

    void StartDialogue()
    {
        textComponent.text = string.Empty;
        index = 0;
        bool isAudio = (toggleAudio != null && index < toggleAudio.Length && toggleAudio[index]);
        bool isCredits = (toggleCredits != null && index < toggleCredits.Length && toggleCredits[index]);
        bool isFull = (fullScreen != null && index < fullScreen.Length && fullScreen[index]);
        bool isMenu = (toggleMenu != null && index < toggleMenu.Length && toggleMenu[index]);
        fullScreenUI.enabled = isFull;
        if (isCredits)
        {
            SceneManager.LoadScene("CreditScene");
        }
        if (isMenu)
        {
            SceneManager.LoadScene("MainMenu");
        }
        if (isAudio && audioSource != null)
        {
            audioSource.Play();
        }
        background.SetActive(isFull);
        fullScreenUI.sprite = fullportraits[index];
        portraitImageUI.sprite = portraits[index];
        QuinnPortraitUI.sprite = quinnportraits[index];
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        // Types each character 1 by 1
        foreach (char c in lines[index].ToCharArray())
        {
            textComponent.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void NextLine()
    {
        if (index < lines.Length - 1)
        {
            index++;
            textComponent.text = string.Empty;
            bool isFull = (fullScreen != null && index < fullScreen.Length && fullScreen[index]);
            bool isAudio = (toggleAudio != null && index < toggleAudio.Length && toggleAudio[index]);
            bool isCredits = (toggleCredits != null && index < toggleCredits.Length && toggleCredits[index]);
            bool isMenu = (toggleMenu != null && index < toggleMenu.Length && toggleMenu[index]);
            fullScreenUI.enabled = isFull;
            background.SetActive(isFull);
            if (isCredits)
            {
                SceneManager.LoadScene("CreditScene");
            }
            if (isAudio && audioSource != null)
            {
                audioSource.Play();
            }
            if (isMenu)
            {
                SceneManager.LoadScene("MainMenu");
            }
            if (index < portraits.Length)
            {
                fullScreenUI.sprite = fullportraits[index];
                portraitImageUI.sprite = portraits[index];
                QuinnPortraitUI.sprite = quinnportraits[index];
            }
            StartCoroutine(TypeLine());
        } else
        {
            background.SetActive(false);
            GridMovement.StopMovement = false;
            if (ToggleFollowUpDialogue)
            {
                FollowUpDialogue.ActivateDialogue();
            }
            gameObject.SetActive(false);
        }
    }
}

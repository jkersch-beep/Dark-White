using UnityEngine;
using UnityEngine.Audio;

public class ItemPickupAudio : MonoBehaviour
{

    public AudioSource audioSource;
    public string activationTag = "Player"; 
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.tag == activationTag)
        {
            audioSource.Play();
        }
    }
}

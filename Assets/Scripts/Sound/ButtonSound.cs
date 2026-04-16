using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioClip clickSound;
    AudioSource audioSource;

    void Start()
    {
        audioSource = FindFirstObjectByType<AudioSource>();
    }

    public void PlayClick()
    {
        if (clickSound != null)
            audioSource.PlayOneShot(clickSound);
    }
}
using UnityEngine;

public class ChestExit : MonoBehaviour
{
    public Sprite openChestSprite;
    public AudioSource openSound;
    public GameObject coinEffect;

    private SpriteRenderer sr;
    private bool isOpened = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void OpenChest()
    {
        Debug.Log("OpenChest CALLED at time: " + Time.time); // 🔥 ADD THIS
        
        if (isOpened) return; // ✅ prevent multiple calls

        isOpened = true;

        Debug.Log("Chest opened!");

        // Change sprite
        if (sr != null && openChestSprite != null)
        {
            sr.sprite = openChestSprite;
            transform.localScale = Vector3.one;
        }

        // 🔥 Spawn coin effect
        if (coinEffect != null)
        {
            Instantiate(coinEffect, transform.position + Vector3.up * 0.3f, Quaternion.identity);
        }

        // Play sound
        if (openSound != null)
        {
            openSound.Play();
        }
    }
}
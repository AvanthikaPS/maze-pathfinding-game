using UnityEngine;

public class Door : MonoBehaviour
{
    public Sprite openDoorSprite;   // assign in Inspector
    public AudioSource openSound;

    private SpriteRenderer sr;
    bool isOpen = false;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Open()
    {
        if (isOpen) return;

        isOpen = true;

        // 🔊 Play sound
        if (openSound != null)
            openSound.Play();

        // 🚪 Change sprite
        if (sr != null && openDoorSprite != null)
            sr.sprite = openDoorSprite;

        // 🚫 Disable collider (IMPORTANT)
        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
    }
}
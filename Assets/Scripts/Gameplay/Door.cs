using UnityEngine;

public class Door : MonoBehaviour
{
    public Sprite openDoorSprite;
    public AudioClip openSound;

    private SpriteRenderer sr;

    private bool isOpen = false; // ✅ MUST BE HERE (class level)

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Open()
    {
        if (isOpen) return;

        isOpen = true;

        if (openSound != null)
            AudioSource.PlayClipAtPoint(openSound, transform.position);

        if (sr != null && openDoorSprite != null)
            sr.sprite = openDoorSprite;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;
    }

    public bool IsOpen() // ✅ used by Node
    {
        return isOpen;
    }
}
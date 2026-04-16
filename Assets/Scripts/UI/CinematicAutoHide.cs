using UnityEngine;

public class CinematicAutoHide : MonoBehaviour
{
    public float hideAfter = 2f;

    void OnEnable()
    {
        Invoke(nameof(Hide), hideAfter);
    }

    void Hide()
    {
        gameObject.SetActive(false);
    }
}
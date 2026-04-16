using UnityEngine;

public class HintHighlighter : MonoBehaviour
{
    public static HintHighlighter Instance;
    public GameObject hintMarker;

    void Awake()
    {
        Instance = this;
        hintMarker.SetActive(false);
    }

    public void Highlight(Vector2 position)
    {
        hintMarker.transform.position = position;
        hintMarker.SetActive(true);
        CancelInvoke();
        Invoke(nameof(Hide), 1.5f);
    }

    public void Hide()
    {
        hintMarker.SetActive(false);
    }

}

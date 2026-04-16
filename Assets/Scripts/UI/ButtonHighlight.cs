using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class SmoothButtonHover : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler
{
    public TextMeshProUGUI text;

    Vector3 originalScale;
    Vector3 targetScale;
    Vector3 velocity;

    void Start()
    {
        originalScale = transform.localScale;   // ✅ store correct scale
        targetScale = originalScale;
    }

    void Update()
    {
        transform.localScale = Vector3.SmoothDamp(
            transform.localScale,
            targetScale,
            ref velocity,
            0.1f
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * 1.05f;   // ✅ FIXED
        text.color = new Color(1f, 0.9f, 0.6f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;           // ✅ FIXED
        text.color = new Color(0.96f, 0.92f, 0.82f);
    }
}
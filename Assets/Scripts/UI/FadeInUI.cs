using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeInUI : MonoBehaviour
{
    public Image fadeImage;
    public float duration = 0.4f;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;

            float alpha = 1 - Mathf.SmoothStep(0, 1, t / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);

            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 0);
    }
}
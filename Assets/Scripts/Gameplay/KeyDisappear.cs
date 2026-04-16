using UnityEngine;
using System.Collections;

public class KeyDisappear : MonoBehaviour
{
    public float duration = 0.3f;

    public void Play()
    {
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        Vector3 startScale = transform.localScale;
        Color startColor = sr.color;

        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / duration;

            // scale down
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);

            // fade out
            sr.color = new Color(startColor.r, startColor.g, startColor.b, 1 - t);

            yield return null;
        }

        Destroy(gameObject);
    }
}
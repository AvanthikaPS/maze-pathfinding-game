using UnityEngine;

public class ExitGlow : MonoBehaviour
{
    public float pulseSpeed = 2f;
    public float minSize = 1.2f;
    public float maxSize = 1.6f;

    void Update()
    {
        float scale = Mathf.Lerp(minSize, maxSize,
            (Mathf.Sin(Time.time * pulseSpeed) + 1) / 2);

        transform.localScale = new Vector3(scale, scale, 1);
    }
}
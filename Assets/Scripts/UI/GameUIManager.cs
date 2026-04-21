using UnityEngine;
using UnityEngine.UI; // Required for Image
using System.Collections; // Required for Coroutines
using TMPro;


public class GameUIManager : MonoBehaviour
{
    public TMP_Text notificationText;
    public GameObject cinematicPanel;
    public GameObject[] hearts;
    public GameObject infinityText;
    public RectTransform stepsIcon;
    public TMP_Text trapText;
    public TMP_Text stepsText;
    public TMP_Text modeText;
    public TMP_Text cinematicText;
    public StaminaSystem stamina;
    public UnityEngine.UI.Image staminaFill;
    public RectTransform staminaBarRect; // Assign the parent container of the stamina bar
    public float lerpSpeed = 5f; // Control how fast the bar moves

    [Header("Shake Settings")]
    public float shakeDuration = 0.35f;
    public float shakeMagnitude = 15f;
    private bool isShaking = false;

    private Vector3 originalPosition;
    private Vector3 originalScale;
    private Vector3 stepsIconOriginalScale;

    void Start()
    {
        stepsIconOriginalScale = stepsIcon.localScale;
        if (staminaBarRect != null)
        {
            originalPosition = staminaBarRect.localPosition;
            originalScale = staminaBarRect.localScale;
        }

        if (GameModeManager.Instance != null &&
            !GameModeManager.Instance.IsHardcore())
        {
            staminaBarRect.gameObject.SetActive(false);
        }

        if (cinematicPanel != null)
        {
            cinematicPanel.SetActive(true);
            ShowCinematicMessage(GetLevelTitle());
        }
    }

    public void ShakeStaminaBar()
    {
        if (isShaking) return;

        StopAllCoroutines();
        StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        isShaking = true;
        float elapsed = 0f;

        staminaBarRect.localScale = originalScale * 1.15f; // quick punch scale

        while (elapsed < shakeDuration)
        {
            float x = Random.Range(-1f, 1f) * shakeMagnitude;
            float y = Random.Range(-1f, 1f) * shakeMagnitude;

            staminaBarRect.localPosition =
                originalPosition + new Vector3(x, y, 0);

            elapsed += Time.deltaTime;
            yield return null;
        }

        staminaBarRect.localPosition = originalPosition;
        staminaBarRect.localScale = originalScale;

        isShaking = false;
    }

    string GetLevelTitle()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        string[] parts = sceneName.Split('_');

        if (parts.Length == 2)
        {
            return parts[0].ToUpper() + " LEVEL " + parts[1];
        }

        return sceneName.ToUpper();
    }

    private float targetFill;

    void Update()
    {
        // Calculate what the fill SHOULD be
        targetFill = stamina.currentStamina / stamina.maxStamina;
        // Smoothly move the current fill toward the target fill
        staminaFill.fillAmount = Mathf.Lerp(staminaFill.fillAmount, targetFill, Time.deltaTime * lerpSpeed);

        // Optional: Change color based on stamina level
        UpdateBarColor();
    }

    void UpdateBarColor()
    {
        // Example: Turn red when stamina is lower than the cost to move (10f)
        if (stamina.currentStamina < stamina.moveCost) 
        {
            staminaFill.color = Color.red;
        }
        else
        {
            staminaFill.color = Color.cyan; // Keeping the "Cyber-Tech" theme
        }
    }

    public void UpdateTopBar(string mode, int lives, int traps, int steps)
    {
        modeText.text = mode;

        UpdateLivesUI(lives);
        // livesText.text = ""; // optional: clear old text

        trapText.text = traps.ToString();
        stepsText.text = steps.ToString();
    }

    public void UpdateLivesUI(int lives)
    {
        Debug.Log("UpdateLivesUI called. Lives = " + lives);
        bool isHardcore = GameModeManager.Instance != null &&
                        GameModeManager.Instance.IsHardcore();

        if (!isHardcore)
        {
            // 🎮 AI MODE → show 1 heart + ∞

            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].SetActive(i == 0); // only first heart
            }

            infinityText.SetActive(true);
        }
        else
        {
            // 🔥 HARDCORE MODE → show hearts based on lives

            infinityText.SetActive(false);

            for (int i = 0; i < hearts.Length; i++)
            {
                hearts[i].SetActive(i < lives);
            }
        }
    }

    public TMP_Text statusText;

    public void ShowMessage(string message)
    {
        StopCoroutine(nameof(NotificationRoutine));
        StartCoroutine(NotificationRoutine(message));
    }

    private IEnumerator NotificationRoutine(string message)
    {
        notificationText.text = message;

        Color c = notificationText.color;
        c.a = 0f;
        notificationText.color = c;

        // Fade In
        float fadeTime = 0.2f;
        float t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(0f, 1f, t / fadeTime);
            notificationText.color = c;
            yield return null;
        }

        yield return new WaitForSeconds(1.5f);

        // Fade Out
        t = 0;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            c.a = Mathf.Lerp(1f, 0f, t / fadeTime);
            notificationText.color = c;
            yield return null;
        }

        notificationText.text = "";
    }

    void ClearMessage()
    {
        statusText.text = "";
    }

    public void ShowCinematicMessage(string message)
    {
        StopAllCoroutines();
        StartCoroutine(CinematicRoutine(message));
    }

    private IEnumerator CinematicRoutine(string message)
    {
        cinematicPanel.SetActive(true);

        cinematicText.text = message;
        cinematicText.transform.localScale = Vector3.zero;

        Image panelImage = cinematicPanel.GetComponent<Image>();
        Color panelColor = panelImage.color;
        panelColor.a = 0f;
        panelImage.color = panelColor;

        float t = 0;
        float duration = 0.4f;

        while (t < duration)
        {
            t += Time.deltaTime;

            panelColor.a = Mathf.Lerp(0f, 0.6f, t / duration);
            panelImage.color = panelColor;

            cinematicText.transform.localScale =
                Vector3.Lerp(Vector3.zero, Vector3.one, t / duration);

            yield return null;
        }
    }

    public void PopStepsIcon()
    {
        StopCoroutine(nameof(PopRoutine));
        StartCoroutine(PopRoutine(stepsIcon));
    }

    IEnumerator PopRoutine(RectTransform icon)
    {
        Vector3 original = stepsIconOriginalScale;
        Vector3 big = original * 1.3f;

        float t = 0;

        while (t < 0.1f)
        {
            t += Time.deltaTime;
            icon.localScale = Vector3.Lerp(original, big, t / 0.1f);
            yield return null;
        }

        t = 0;

        while (t < 0.1f)
        {
            t += Time.deltaTime;
            icon.localScale = Vector3.Lerp(big, original, t / 0.1f);
            yield return null;
        }
        icon.localScale = original;
    }
}




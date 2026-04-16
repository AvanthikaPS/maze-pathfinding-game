using UnityEngine;
using TMPro;
using System.Collections;

public class ResultUIManager : MonoBehaviour
{
    public GameObject resultPanel;

    public TMP_Text aiPathText;
    public TMP_Text playerPathText;
    public TMP_Text efficiencyText;
    public GameObject[] stars;
    public AudioClip starSound; 
    public AudioSource audioSource;
    public AudioClip victorySound;
    public ParticleSystem confetti;
    public CanvasGroup flashCanvas;
    public GameObject aiGroup;
    public GameObject hardcoreGroup;
    public TMP_Text scoreText;
    public TMP_Text rankText;
    // public TMP_Text starText;

    public void ShowResult(int aiLength, int playerLength, float efficiency, int stars)
    {
        resultPanel.SetActive(true);

        aiPathText.text = aiLength.ToString();
        playerPathText.text = playerLength.ToString();
        efficiencyText.text = efficiency.ToString("F0") + "%";
        StartCoroutine(AnimateStars(stars));
        confetti.Play();
        audioSource.PlayOneShot(victorySound);
        StartCoroutine(FlashEffect());
        aiGroup.SetActive(true);
        hardcoreGroup.SetActive(false);

        // starText.text = "Rating:";
        // for (int i = 0; i < stars; i++)
        //     starText.text += "*";
    }
    public void ShowHardcoreResult(int score, string rank)
    {
        resultPanel.SetActive(true);

        aiPathText.text = "Hardcore"; 
        scoreText.text = "0";
        rankText.text = "";

        StartCoroutine(AnimateScore(score));
        StartCoroutine(AnimateRank(rank));
        foreach (GameObject star in stars)
        {
            star.SetActive(false);
        }
        confetti.Play();
        audioSource.PlayOneShot(victorySound);
        StartCoroutine(FlashEffect());
        aiGroup.SetActive(false);
        hardcoreGroup.SetActive(true);
        // starText.text = ""; // Clear stars for hardcore
    }
    IEnumerator AnimateScore(int finalScore)
    {
        int current = 0;

        while (current < finalScore)
        {
            current += Mathf.CeilToInt(finalScore * Time.deltaTime * 2);

            if (current > finalScore)
                current = finalScore;

            scoreText.text = current.ToString();

            yield return null;
        }
    }
    IEnumerator AnimateRank(string rank)
    {
        rankText.text = "";

        yield return new WaitForSeconds(0.5f);

        rankText.text = rank;

        rankText.transform.localScale = Vector3.zero;

        float t = 0;

        while (t < 0.2f)
        {
            t += Time.deltaTime;
            rankText.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 1.3f, t / 0.2f);
            yield return null;
        }

        t = 0;

        while (t < 0.1f)
        {
            t += Time.deltaTime;
            rankText.transform.localScale = Vector3.Lerp(Vector3.one * 1.3f, Vector3.one, t / 0.1f);
            yield return null;
        }
    }
    void ShowStars(int count)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].SetActive(i < count);
        }
    }
    IEnumerator AnimateStars(int count)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].SetActive(false);
        }

        yield return new WaitForSeconds(0.3f);

        for (int i = 0; i < count; i++)
        {
            stars[i].SetActive(true);
            StartCoroutine(PopStar(stars[i].transform));
            if (starSound != null)
            {
                AudioSource.PlayClipAtPoint(starSound, Camera.main.transform.position);
            }

            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator PopStar(Transform star)
    {
        star.localScale = Vector3.zero;

        float t = 0;

        while (t < 0.2f)
        {
            t += Time.deltaTime;
            star.localScale = Vector3.Lerp(Vector3.zero, Vector3.one * 1.2f, t / 0.2f);
            yield return null;
        }

        t = 0;

        while (t < 0.1f)
        {
            t += Time.deltaTime;
            star.localScale = Vector3.Lerp(Vector3.one * 1.2f, Vector3.one, t / 0.1f);
            yield return null;
        }
    }
    IEnumerator FlashEffect()
    {
        flashCanvas.alpha = 1;

        yield return new WaitForSeconds(0.1f);

        float t = 0;

        while (t < 0.3f)
        {
            t += Time.deltaTime;
            flashCanvas.alpha = Mathf.Lerp(1, 0, t / 0.3f);
            yield return null;
        }
    }
}

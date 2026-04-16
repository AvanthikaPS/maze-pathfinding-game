using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    bool loading = false;

    public void LoadNextLevel()
    {
        if (loading) return;
        loading = true;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log("Next Level pressed. Current index: " + currentIndex);

        SceneManager.LoadScene(currentIndex + 1);
    }

    public void RestartLevel()
    {
        if (loading) return;
        loading = true;

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log("Restart pressed. Current index: " + currentIndex);

        SceneManager.LoadScene(currentIndex);
    }

    public void LoadLevel(int index)
    {
        SceneManager.LoadScene(index);
    }
}
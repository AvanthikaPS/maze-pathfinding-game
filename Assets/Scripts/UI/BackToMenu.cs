using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToMenu : MonoBehaviour
{
    public string mainMenuSceneName = "MainMenu";

    public void GoToMenu()
    {
        Time.timeScale = 1f; // reset in case game was paused
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

public class ModeSelectUI : MonoBehaviour
{
    public void SelectAI()
    {
        Debug.Log("AI Selected");
        GameModeManager.Instance.CurrentMode = GameMode.AI;
        // SceneManager.LoadScene("LevelSelect");
    }

    public void SelectHardcore()
    {
        Debug.Log("Hardcore Selected");
        GameModeManager.Instance.CurrentMode = GameMode.Hardcore;
        // SceneManager.LoadScene("LevelSelect");
    }

    public void BackToStart()
    {
        SceneManager.LoadScene("Start");
    }
}
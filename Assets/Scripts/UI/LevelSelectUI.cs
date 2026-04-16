using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectUI : MonoBehaviour
{
    public void SelectBeginner()
    {
        SceneManager.LoadScene("Beginner_1");
    }

    public void SelectIntermediate()
    {
        SceneManager.LoadScene("Intermediate_1");
    }

    public void SelectAdvanced()
    {
        SceneManager.LoadScene("Advanced_1");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
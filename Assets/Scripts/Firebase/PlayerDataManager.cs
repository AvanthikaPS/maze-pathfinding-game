using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class PlayerDataManager : MonoBehaviour
{
    public TMP_InputField nameInput;
    public static string playerName = "Player";

    public void SetPlayerName()
    {
        // ✅ Set player name
        if (!string.IsNullOrEmpty(nameInput.text))
            playerName = nameInput.text;
        else
            playerName = "Player";

        Debug.Log("Player Name: " + playerName);

        // ❌ REMOVE FIREBASE SAVE FROM HERE

        // 🔥 GO TO MAIN MENU
        SceneManager.LoadScene("MainMenu");
    }
}
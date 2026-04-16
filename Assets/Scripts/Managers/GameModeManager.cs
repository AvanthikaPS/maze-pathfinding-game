using UnityEngine;

public class GameModeManager : MonoBehaviour
{
    public static GameModeManager Instance;

    public GameMode CurrentMode;   // 🔥 THIS WAS MISSING

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool IsHardcore()
    {
        return CurrentMode == GameMode.Hardcore;
    }

    public bool IsAI()
    {
        return CurrentMode == GameMode.AI;
    }
}
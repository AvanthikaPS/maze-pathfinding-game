using UnityEngine;
using System.Collections; 
using System.Collections.Generic;

public class PathComparisonManager : MonoBehaviour
{
    public GridPlayerMovement playerMovement;
    public GridManager gridManager;
    public ResultUIManager resultUI;

    AStarPathfinder pathfinder;
    List<Node> aiPath; // store AI path so ShowPaths can access it

    void Start()
    {
        pathfinder = FindFirstObjectByType<AStarPathfinder>();
    }

    public void ComparePaths()
    {
        if (pathfinder == null ||
            playerMovement == null ||
            playerMovement.playerPath == null ||
            resultUI == null)
        {
            Debug.LogError("ComparePaths failed: Missing reference");
            return;
        }

        if (GameModeManager.Instance.IsHardcore())
        {
            CalculateHardcoreScore();
        }
        else
        {
            CalculateAIModeScore();
        }
    }

    void CalculateAIModeScore()
    {
        List<Node> playerPath = playerMovement.playerPath;

        if (playerPath.Count <= 1)
        {
            Debug.LogWarning("Player has not moved yet.");
            return;
        }

        aiPath = pathfinder.FindPath(
            playerPath[0].worldPosition,
            pathfinder.target.position
        );

        int playerLength = playerPath.Count - 1;
        int aiLength = aiPath.Count;

        float efficiency = ((float)aiLength / playerLength) * 100f;

        efficiency -= playerMovement.trapCount * 5f;
        efficiency = Mathf.Clamp(efficiency, 0f, 100f);

        int stars = CalculateStars(efficiency);

        Debug.Log("AI Path Length: " + aiLength);
        Debug.Log("Player Path Length: " + playerLength);
        Debug.Log("Efficiency: " + efficiency + "%");
        Debug.Log("Stars Awarded: " + stars + "⭐");

        StartCoroutine(ShowResultDelayed(aiLength, playerLength, efficiency, stars));

        // Delay path drawing slightly so result UI appears first
        Invoke(nameof(ShowPaths), 1f);
    }
    public IEnumerator ShowResultDelayed(int aiLength, int playerLength, float efficiency, int stars)
    {
        yield return new WaitForSeconds(2f);
        #if !UNITY_WEBGL

        if (FirebaseManager.Instance != null && FirebaseManager.Instance.IsReady &&
            FirestoreManager.Instance != null)
        {
            FirestoreManager.Instance.SavePlayerData(
                PlayerDataManager.playerName,
                "AI",
                playerLength,
                stars * 100,
                efficiency
            );
        }
        else
        {
            Debug.LogWarning("Firebase not ready or FirestoreManager missing!");
        }
        #endif
        resultUI.ShowResult(aiLength, playerLength, efficiency, stars);
    }

    void ShowPaths()
    {
        PathVisualizer visualizer = FindFirstObjectByType<PathVisualizer>();

        if (visualizer != null)
        {
            visualizer.ShowPlayerPath(playerMovement.playerPath);
            visualizer.ShowPath(aiPath, Color.green);
        }
    }

    void CalculateHardcoreScore()
    {
        int baseScore = 1000;

        int trapPenalty = playerMovement.trapCount * 100;
        int respawnPenalty = playerMovement.respawnCount * 50;
        int timePenalty = Mathf.RoundToInt(Time.timeSinceLevelLoad);

        int score = baseScore - trapPenalty - respawnPenalty - timePenalty;

        if (score < 0)
            score = 0;

        string rank;

        if (score >= 900) rank = "S";
        else if (score >= 700) rank = "A";
        else if (score >= 500) rank = "B";
        else rank = "C";

        Debug.Log("Hardcore Score: " + score);
        Debug.Log("Rank: " + rank);

        StartCoroutine(ShowHardcoreResultDelayed(score, rank));
    }
    public IEnumerator ShowHardcoreResultDelayed(int score, string rank)
    {
        yield return new WaitForSeconds(2f);
        #if !UNITY_WEBGL

        if (FirebaseManager.Instance != null && FirebaseManager.Instance.IsReady &&
            FirestoreManager.Instance != null)
        {
            FirestoreManager.Instance.SavePlayerData(
                PlayerDataManager.playerName,
                "Hardcore",
                0,
                score,
                0
            );
        }
        else
        {
            Debug.LogWarning("Firebase not ready or FirestoreManager missing!");
        }
        #endif

        resultUI.ShowHardcoreResult(score, rank);
    }

    int CalculateStars(float efficiency)
    {
        if (efficiency >= 90) return 3;
        if (efficiency >= 70) return 2;
        return 1;
    }
}
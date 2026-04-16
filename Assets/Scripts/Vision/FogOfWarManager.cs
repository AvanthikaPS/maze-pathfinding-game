using UnityEngine;

public class FogOfWarManager : MonoBehaviour
{
    public int revealRadius = 2;
    GridManager grid;

    void Start()
    {
        grid = FindFirstObjectByType<GridManager>();
        if (GameModeManager.Instance != null &&
            GameModeManager.Instance.IsHardcore())
        {
            revealRadius = 1;
        }
    }

    public void Reveal(Node centerNode)
    {
        if (centerNode == null) return;

        foreach (Node node in grid.GetAllNodes())
        {
            int dist = Mathf.Abs(node.gridX - centerNode.gridX)
                    + Mathf.Abs(node.gridY - centerNode.gridY);

            if (dist <= revealRadius)
            {
                node.isRevealed = true;

                if (node.fogOverlay != null)
                {
                    node.RevealSmooth(this);
                }
            }
        }
    }

}

using UnityEngine;

public class Node
{
    public NodeType nodeType;
    public int movementCost;
    public TimedTrap timedTrap;
    public GameObject fogOverlay;
    private SpriteRenderer fogRenderer;
    public bool isRevealed;

    public Vector2 worldPosition;
    public int gridX;
    public int gridY;
    public GameObject doorObject;
    public GameObject keyObject;
    public GameObject exitObject;

    // A* costs
    public int gCost;
    public int hCost;
    public Node parent;

    public int fCost => gCost + hCost;

    public void InitFog()
    {
        if (fogOverlay != null)
            fogRenderer = fogOverlay.GetComponent<SpriteRenderer>();
    }
    public void RevealSmooth(MonoBehaviour runner)
    {
        if (fogRenderer != null)
            runner.StartCoroutine(FadeOutFog());
    }
    System.Collections.IEnumerator FadeOutFog()
    {
        float duration = 0.5f;
        float t = 0;

        Color color = fogRenderer.color;

        while (t < duration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(1, 0, t / duration);
            fogRenderer.color = color;
            yield return null;
        }

        if (fogOverlay != null)
            fogOverlay.SetActive(false);
    }

    public bool IsWalkable
    {
        get
        {
            // 🚧 Walls
            if (nodeType == NodeType.Wall)
                return false;

            // 🚪 Doors
            if (nodeType == NodeType.Door)
            {
                if (doorObject == null) return false;

                Door door = doorObject.GetComponent<Door>();
                return door != null && door.IsOpen();
            }

            // ⚠️ Active traps
            if (timedTrap != null && timedTrap.IsActive())
                return false;

            return true;
        }
    }

    public bool IsDynamic
    {
        get
        {
            return nodeType == NodeType.Door || nodeType == NodeType.Trap;
        }
    }

    public Node(NodeType type, Vector2 worldPos, int x, int y)
    {
        nodeType = type;
        worldPosition = worldPos;
        gridX = x;
        gridY = y;

        movementCost = GetCostByType(type);
    }

    int GetCostByType(NodeType type)
    {
        switch (type)
        {
            case NodeType.Trap:
                return 5;           // penalty
            case NodeType.Door:
                return 1;           // higher cost unless unlocked
            case NodeType.Key:
                return 1;           // attractive
            case NodeType.Checkpoint:
                return 1;           // neutral
            case NodeType.Walkable:
            case NodeType.Exit:
                return 1;
            case NodeType.Wall:
            default:
                return int.MaxValue;
        }
    }

    public bool IsTemporarilyBlocked()
    {
        if (timedTrap == null)
            return false;

        return timedTrap.IsActive();
    }
}

using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;


public class GridManager : MonoBehaviour
{
    public Vector2 gridWorldSize = new Vector2(10, 10);
    public float nodeRadius = 0.5f;
    public List<Node> path;
    public Tilemap floorTilemap;
    public Tilemap wallTilemap;

    public TileBase floorTile;
    public TileBase wallTile;

    public LayerMask wallMask;
    public LayerMask doorMask;
    public LayerMask trapMask;
    public LayerMask keyMask;
    public LayerMask checkpointMask;
    public LayerMask exitMask;
    public Sprite fogSprite;


    Node[,] grid;
    float nodeDiameter;
    int gridSizeX, gridSizeY;

    void Start()
    {
        nodeDiameter = nodeRadius * 2;
        gridSizeX = Mathf.RoundToInt(gridWorldSize.x / nodeDiameter);
        gridSizeY = Mathf.RoundToInt(gridWorldSize.y / nodeDiameter);

        CreateGrid();
    }

    void CreateGrid()
    {
        // floorTilemap.ClearAllTiles();
        // wallTilemap.ClearAllTiles();
        grid = new Node[gridSizeX, gridSizeY];
        Vector2 worldBottomLeft =
            (Vector2)transform.position
            - Vector2.right * gridWorldSize.x / 2
            - Vector2.up * gridWorldSize.y / 2;

        for (int x = 0; x < gridSizeX; x++)
        {
            for (int y = 0; y < gridSizeY; y++)
            {
                Vector2 worldPoint =
                    worldBottomLeft
                    + Vector2.right * (x * nodeDiameter + nodeRadius)
                    + Vector2.up * (y * nodeDiameter + nodeRadius);

                Collider2D wallCol = Physics2D.OverlapPoint(worldPoint, wallMask);
                Collider2D doorCol = Physics2D.OverlapPoint(worldPoint, doorMask);
                Collider2D trapCol = Physics2D.OverlapPoint(worldPoint, trapMask);
                Collider2D keyCol = Physics2D.OverlapPoint(worldPoint, keyMask);
                Collider2D checkpointCol = Physics2D.OverlapPoint(worldPoint, checkpointMask);
                Collider2D exitCol = Physics2D.OverlapPoint(worldPoint, exitMask);

                bool isWall = wallCol != null;
                bool isDoor = doorCol != null;
                bool isTrap = trapCol != null;
                bool isKey = keyCol != null;
                bool isCheckpoint = checkpointCol != null;
                bool isExit = exitCol != null;

                NodeType type = NodeType.Walkable;

                if (isWall)
                    type = NodeType.Wall;
                else if (isDoor)
                    type = NodeType.Door;
                else if (isExit)
                {
                    Debug.Log("Exit detected at " + x + "," + y);
                    type = NodeType.Exit;
                }
                else if (isKey)
                    type = NodeType.Key;
                else if (isTrap)
                    type = NodeType.Trap;
                else if (isCheckpoint)
                    type = NodeType.Checkpoint;

                Node newNode = new Node(type, worldPoint, x, y);
                bool isBoundary =
                    x == 0 || y == 0 ||
                    x == gridSizeX - 1 ||
                    y == gridSizeY - 1;

                if (isExit && exitCol != null)
                {
                    newNode.exitObject = exitCol.gameObject;
                }

                if (isKey && keyCol != null)
                {
                    newNode.keyObject = keyCol.gameObject;
                }

                if (isDoor && doorCol != null)
                {
                    newNode.doorObject = doorCol.gameObject;
                }

                if (isTrap && trapCol != null)
                {
                    TimedTrap trapScript = trapCol.GetComponent<TimedTrap>();

                    if (trapScript != null)
                    {
                        newNode.timedTrap = trapScript;
                    }
                }
               // 🟣 FOG SPAWN CODE STARTS HERE
                if (fogSprite != null &&
                    !isBoundary &&
                    GameModeManager.Instance != null &&
                    GameModeManager.Instance.IsHardcore())
                {
                    {
                        GameObject fog = new GameObject("Fog");
                        SpriteRenderer sr = fog.AddComponent<SpriteRenderer>();

                        sr.sprite = fogSprite;
                        float variation = Random.Range(0.85f, 1f);
                        sr.color = new Color(0f, 0f, 0f, 0.35f + Random.Range(0f, 0.05f));
                        sr.color = new Color(0.43f, 0.41f, 0.38f, 1.2f * variation);
                        sr.sortingOrder = 10; // render above tiles

                        fog.transform.position = worldPoint;
                        fog.transform.localScale = Vector3.one * nodeDiameter * 0.96f;

                        newNode.fogOverlay = fog;
                        newNode.InitFog();
                    }
                }
                // 🟣 FOG SPAWN CODE ENDS HERE

                grid[x, y] = newNode;
            }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawWireCube(transform.position, gridWorldSize);

        if (grid != null)
        {
            foreach (Node node in grid)
            {
                switch (node.nodeType)
                {
                    case NodeType.Wall:
                        Gizmos.color = Color.red;
                        break;
                    case NodeType.Exit:
                        Gizmos.color = Color.green;
                        break;
                    default:
                        Gizmos.color = Color.white;
                        break;
                }

                Gizmos.DrawCube(node.worldPosition, Vector3.one * (nodeDiameter - 0.05f));
            }
        }
        if (path != null)
        {
            Gizmos.color = Color.cyan;
            foreach (Node node in path)
            {
                Gizmos.DrawCube(node.worldPosition, Vector3.one * (nodeDiameter - 0.05f));
            }
        }

    }
    public Node NodeFromWorldPoint(Vector2 worldPosition)
    {
        float percentX = (worldPosition.x + gridWorldSize.x / 2) / gridWorldSize.x;
        float percentY = (worldPosition.y + gridWorldSize.y / 2) / gridWorldSize.y;

        percentX = Mathf.Clamp01(percentX);
        percentY = Mathf.Clamp01(percentY);

        int x = Mathf.RoundToInt((gridSizeX - 1) * percentX);
        int y = Mathf.RoundToInt((gridSizeY - 1) * percentY);

        return grid[x, y];
    }

    public List<Node> GetNeighbours(Node node)
    {
        List<Node> neighbours = new List<Node>();

        int[,] directions = new int[,]
        {
            { 0, 1 },   // Up
            { 1, 0 },   // Right
            { 0, -1 },  // Down
            { -1, 0 }   // Left
        };

        for (int i = 0; i < 4; i++)
        {
            int checkX = node.gridX + directions[i, 0];
            int checkY = node.gridY + directions[i, 1];

            if (checkX >= 0 && checkX < gridSizeX &&
                checkY >= 0 && checkY < gridSizeY)
            {
                neighbours.Add(grid[checkX, checkY]);
            }
        }

        return neighbours;
    }

    public Node GetNode(int x, int y)
    {
        if (x >= 0 && x < gridSizeX && y >= 0 && y < gridSizeY)
            return grid[x, y];

        return null;
    }

    public IEnumerable<Node> GetAllNodes()
    {
        foreach (Node n in grid)
            yield return n;
    }


}


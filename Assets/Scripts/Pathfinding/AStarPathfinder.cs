using System.Collections.Generic;
using UnityEngine;

public class AStarPathfinder : MonoBehaviour
{
    GridManager grid;
    public Transform player;
    public Transform target;

    List<Node> finalPath;
    public List<Node> evaluationPath;
    List<Node> hintPath;


    void Awake()
    {
        grid = FindFirstObjectByType<GridManager>();
    }

    void Start()
    {
        evaluationPath = FindPath(player.position, target.position);
    }


    public List<Node> FindPath(Vector2 startPos, Vector2 targetPos)
    {
        foreach (Node node in grid.GetAllNodes())
        {
            node.gCost = int.MaxValue;
            node.hCost = 0;
            node.parent = null;
        }

        Node startNode = grid.NodeFromWorldPoint(startPos);
        Node targetNode = grid.NodeFromWorldPoint(targetPos);

        List<Node> openSet = new List<Node>();
        HashSet<Node> closedSet = new HashSet<Node>();
        startNode.gCost = 0;
        startNode.hCost = GetDistance(startNode, targetNode);

        openSet.Add(startNode);

        while (openSet.Count > 0)
        {
            Node currentNode = openSet[0];

            for (int i = 1; i < openSet.Count; i++)
            {
                if (openSet[i].fCost < currentNode.fCost ||
                (openSet[i].fCost == currentNode.fCost &&
                    openSet[i].hCost < currentNode.hCost))
                {
                    currentNode = openSet[i];
                }
            }

            openSet.Remove(currentNode);
            closedSet.Add(currentNode);

            if (currentNode == targetNode)
            {
                RetracePath(startNode, targetNode);
                return finalPath;
            }

            foreach (Node neighbour in grid.GetNeighbours(currentNode)) // ✅ THIS WAS MISSING
            {
                if (!neighbour.IsWalkable || closedSet.Contains(neighbour))
                    continue;

                int newCostToNeighbour = currentNode.gCost + neighbour.movementCost;

                if (newCostToNeighbour < neighbour.gCost || !openSet.Contains(neighbour))
                {
                    neighbour.gCost = newCostToNeighbour;
                    neighbour.hCost = GetDistance(neighbour, targetNode);
                    neighbour.parent = currentNode;

                    if (!openSet.Contains(neighbour))
                        openSet.Add(neighbour);
                }
            }
        }
        return finalPath;
    }

    void RetracePath(Node startNode, Node endNode)
    {
        finalPath = new List<Node>();
        Node currentNode = endNode;

        while (currentNode != startNode)
        {
            finalPath.Add(currentNode);
            currentNode = currentNode.parent;
        }

        finalPath.Reverse();
        
    }

    int GetDistance(Node a, Node b)
    {
        return Mathf.Abs(a.gridX - b.gridX) + Mathf.Abs(a.gridY - b.gridY);
    }

    public Node GetNextHintNode(Vector2 fromPosition)
    {
        hintPath = FindPath(fromPosition, target.position);

        if (hintPath == null || hintPath.Count == 0)
            return null;

        return hintPath[0];
    }



}

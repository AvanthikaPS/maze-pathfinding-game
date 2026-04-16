using UnityEngine;
using System.Collections.Generic;

public class PathVisualizer : MonoBehaviour
{
    public GameObject nodeMarkerPrefab;

    List<GameObject> markers = new List<GameObject>();

    public void ShowPath(List<Node> path, Color color)
    {
        ClearPath();

        foreach (Node node in path)
        {
            GameObject marker = Instantiate(nodeMarkerPrefab, node.worldPosition, Quaternion.identity);

            SpriteRenderer sr = marker.GetComponent<SpriteRenderer>();
            sr.color = color;

            markers.Add(marker);
        }
    }

    public void ShowPlayerPath(List<Node> path)
    {
        foreach (Node node in path)
        {
            GameObject marker = Instantiate(nodeMarkerPrefab, node.worldPosition, Quaternion.identity);

            SpriteRenderer sr = marker.GetComponent<SpriteRenderer>();
            sr.color = Color.blue;

            markers.Add(marker);
        }
    }

    public void ClearPath()
    {
        foreach (var m in markers)
            Destroy(m);

        markers.Clear();
    }
}
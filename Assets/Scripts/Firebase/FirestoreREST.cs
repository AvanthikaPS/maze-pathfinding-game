using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

public class FirestoreREST : MonoBehaviour
{
    string projectId = "mazegame-33e0d";

    public void SaveData(string playerName, string mode, int score)
    {
        StartCoroutine(SendData(playerName, mode, score));
    }

    IEnumerator SendData(string playerName, string mode, int score)
    {
        string url = $"https://firestore.googleapis.com/v1/projects/{projectId}/databases/(default)/documents/players";

        string json = @"
        {
            ""fields"": {
                ""name"": { ""stringValue"": """ + playerName + @""" },
                ""mode"": { ""stringValue"": """ + mode + @""" },
                ""score"": { ""integerValue"": """ + score + @""" }
            }
        }";

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("✅ Data saved to Firebase (REST)");
        }
        else
        {
            Debug.LogError("❌ Error: " + request.error);
        }
    }
}
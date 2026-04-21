#if !UNITY_WEBGL
using UnityEngine;
using Firebase.Firestore;
using Firebase.Extensions;
using System.Collections.Generic;

public class FirestoreManager : MonoBehaviour
{
    public static FirestoreManager Instance;
    FirebaseFirestore db;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        db = FirebaseFirestore.DefaultInstance;
    }

    public void SavePlayerData(string name, string mode, int steps, int score, float efficiency)
    {
        Dictionary<string, object> data = new Dictionary<string, object>()
        {
            { "name", name },
            { "mode", mode },
            { "steps", steps },
            { "score", score },
            { "efficiency", efficiency }
        };

        db.Collection("players")
          .Document(name)
          .Collection("modes")
          .Document(mode)
          .SetAsync(data)
          .ContinueWithOnMainThread(task =>
        {
            if (task.IsCompleted)
            {
                Debug.Log("Data saved successfully!");
            }
            else
            {
                Debug.LogError("Error saving data");
            }
        });
    }
}
#endif
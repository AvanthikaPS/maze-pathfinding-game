using UnityEngine;
using UnityEngine.EventSystems;

public class ClearUISelection : MonoBehaviour
{
    void Start()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
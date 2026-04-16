using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    public float maxStamina = 100f;
    public float currentStamina;
    public float moveCost = 10f;
    public float regenRate = 15f;
    public bool canRegen = true;

    void Start()
    {
        currentStamina = maxStamina;

        if (GameModeManager.Instance != null &&
            !GameModeManager.Instance.IsHardcore())
        {
            enabled = false; // disable stamina system
        }
    }

    public bool CanMove()
    {
        return currentStamina >= moveCost;
    }

    public void Consume()
    {
        currentStamina -= moveCost;
    }

    void Update()
    {
        if (!canRegen) return;

        if (currentStamina < maxStamina)
        {
            currentStamina += regenRate * Time.deltaTime;
            currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
        }
    }
}

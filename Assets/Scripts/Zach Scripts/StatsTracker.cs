using TMPro;
using UnityEngine;

public class StatsTracker : MonoBehaviour
{
    TextMeshProUGUI jumpLevel;
    TextMeshProUGUI speedLevel;
    TextMeshProUGUI HealthLevel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PowerupCollider.collected += OnPowerUp;
    }
    private void OnPowerUp(string powerUpType)
    {

    }
}

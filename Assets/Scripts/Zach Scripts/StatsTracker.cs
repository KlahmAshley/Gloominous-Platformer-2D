using TMPro;
using UnityEngine;

public class StatsTracker : MonoBehaviour
{
    TextMeshProUGUI jumpLevel;
    [SerializeField] TextMeshProUGUI speedLevel;
    TextMeshProUGUI healthLevel;
    int speed = 1;
    int jump = 1;
    int health = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PowerupCollider.Collected += OnPowerUp;
        PlayerMovement.healthChanged += OnHealthDown;
        speedLevel = GameObject.Find("SpeedText").GetComponent<TextMeshProUGUI>();
    }
    private void OnLevelWasLoaded(int level)
    {
        speedLevel = GameObject.Find("SpeedText").GetComponent<TextMeshProUGUI>();
        jumpLevel = GameObject.Find("JumpText").GetComponent<TextMeshProUGUI>();
        healthLevel = GameObject.Find("HealthText").GetComponent<TextMeshProUGUI>();
    }
    private void OnPowerUp(string powerUpType)
    {
        if (powerUpType == "Speed")
        {
            speed++;
            speedLevel.text = "Speed: " + speed.ToString();
        }
        if (powerUpType == "Jump")
        {
            jump++;
            jumpLevel.text = "Jump: " + jump.ToString();
        }
        if (powerUpType == "Big")
        {
            health++;
            healthLevel.text = "Health: " + health.ToString();
        }
    }
    private void OnHealthDown()
    {
        health--;
        healthLevel.text = "Health: " + health.ToString();
    }
}

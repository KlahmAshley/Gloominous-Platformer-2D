using UnityEngine;

public class PPlacerTest : MonoBehaviour
{
    [SerializeField] PowerupFactory powerupFactory;

    void Start()
    {
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(17.51f, -3.82f));
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(-16.95f, 14.01f));
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(21.98f, -0.94f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(43.68f, 1.15f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(8.9f, -7.8f));
        powerupFactory.CreatePower(Powerups.Big, new Vector2(-12.03f, -4.00f));
        powerupFactory.CreatePower(Powerups.Big, new Vector2(42.99f, 13.51f));
        powerupFactory.CreatePower(Powerups.Big, new Vector2(32.78f, -7.84f));
    }
}

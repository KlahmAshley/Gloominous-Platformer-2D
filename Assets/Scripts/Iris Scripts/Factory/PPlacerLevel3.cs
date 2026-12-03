using UnityEngine;

public class PPlacerLevel3 : MonoBehaviour
{
    [SerializeField] PowerupFactory powerupFactory;

    void Start()
    {
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(29.57f, -8.24f));
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(-14.81f, 7.65f));
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(42.53f, 2.01f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(32.04f, -8.24f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(50.17f, -1.82f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(10.03f, 5.61f));
        powerupFactory.CreatePower(Powerups.Big, new Vector2(28.51f, 12.61f));
    }
}

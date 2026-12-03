using UnityEngine;

public class PPlacerLevel2 : MonoBehaviour
{
    [SerializeField] PowerupFactory powerupFactory;

    void Start()
    {
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(16.01f, -7.82f));
        powerupFactory.CreatePower(Powerups.Speed, new Vector2(-9.45f, 13.11f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(-4.44f, -1.81f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(21.96f, 2.3f));
        powerupFactory.CreatePower(Powerups.Jump, new Vector2(3.5f, 9.04f));
        powerupFactory.CreatePower(Powerups.Big, new Vector2(25.96f, 6.07f));
    }
}

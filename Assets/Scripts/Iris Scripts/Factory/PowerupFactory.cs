using System.Collections.Generic;
using UnityEngine;

public enum Powerups
{
    Speed,
    Jump,
    Big
}

public class PowerupFactory : MonoBehaviour
{
    public Dictionary<Powerups, GameObject> powerLookup = new Dictionary<Powerups, GameObject>();

    void Awake()
    {
        powerLookup.Add(Powerups.Speed, Resources.Load("Prefabs/Powerup_Speed") as GameObject);
        powerLookup.Add(Powerups.Jump, Resources.Load("Prefabs/Powerup_Jump") as GameObject);
        powerLookup.Add(Powerups.Big, Resources.Load("Prefabs/Powerup_Big") as GameObject);
    }

    public GameObject CreatePower(Powerups type, Vector3 position)
    {
        GameObject power = null;
        power = powerLookup[type];
        return Instantiate(power, position, Quaternion.identity);
    }
}
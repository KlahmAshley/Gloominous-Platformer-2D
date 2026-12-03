using UnityEngine;

public class GreenOrb : MonoBehaviour, IOrb
{
    public SpriteRenderer PlayerSprite;

    public void Collect(SpriteRenderer PlayerSprite, Color OrbColor)
    {
        PlayerSprite.color = OrbColor;
    }
}

using UnityEngine;
using TMPro;

public class OrbTypeTracker : Singleton<OrbTypeTracker>
{
    private TextMeshProUGUI orbText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void OnEnable()
    {
        OrbCollision.OnColourChanged += UpdateColour;
        PlayerMovement.OnColourChanged += UpdateColour;
    }

    private void UpdateColour(string orbColor)
    {
        orbText = GameObject.Find("OrbText").GetComponent<TextMeshProUGUI>();

        if (orbColor != "White" && orbColor != null)
        {
            orbText.text = "Orb: " + orbColor.Insert(orbColor.IndexOf('O'), " ");
        }
        else
        {
            orbText.text = "Orb: None";
        }
    }
}

using UnityEngine;
using System;

public class PowerupCollider : MonoBehaviour
{
    [SerializeField] PlayerMovement player;
    public AudioSource powerUpSound;
    public static event Action Pickup;
    public static event Action<string> Collected;


    void Awake()
    {
        if (player == null)
        {
            player = GetComponent<PlayerMovement>();
        }

        AudioManager audioManager = UnityEngine.Object.FindFirstObjectByType<AudioManager>().GetComponent<AudioManager>();
        powerUpSound = audioManager.powerUpSound;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("SpeedPower"))
        {
            Pickup?.Invoke();
            AudioManager.Instance.PlaySound(powerUpSound);
            player.moveSpeed += 4;
            collision.gameObject.SetActive(false);
            Collected.Invoke("Speed");
            
        }
        else if (collision.CompareTag("JumpPower"))
        {
            Pickup?.Invoke();
            AudioManager.Instance.PlaySound(powerUpSound);
            player.jumpForce += 3;
            collision.gameObject.SetActive(false);
            Collected.Invoke("Jump");
        }
        else if (collision.CompareTag("BigPower"))
        {
            Pickup?.Invoke();
            AudioManager.Instance.PlaySound(powerUpSound);
            player.ChangeHealth(1);
            collision.gameObject.SetActive(false);
            Collected.Invoke("Big");
        }
    }
}

















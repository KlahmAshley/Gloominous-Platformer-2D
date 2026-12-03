using UnityEngine;
using System.Collections.Generic;
using System;

public class BulletSpawner : MonoBehaviour
{
    Queue<Bullet> bullets = new Queue<Bullet>();
    [SerializeField] int chamberSize = 3;
    PlayerMovement playerMovement;
    public static event Action BulletShot;

    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        for (int i = 0; i < chamberSize; i++) {
            Bullet bullet = Instantiate(Resources.Load("Prefabs/Bullet") as GameObject).GetComponent<Bullet>();
            bullet.SetPlayerReference(playerMovement);
            bullets.Enqueue(bullet);
        }
    }

    public void Shoot(Color bulletColour)
    {
        Bullet next = bullets.Dequeue();
        next.Despawn();
        next.Spawn(bulletColour);
        bullets.Enqueue(next);
        BulletShot?.Invoke();
    }
}

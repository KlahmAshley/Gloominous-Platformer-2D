using UnityEngine;
using System;
public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected Rigidbody2D rb;
    public float moveSpeed = 5f;
    public EnemyType enemyType;
    public static event Action Death;
    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        Move();
    }

    protected virtual void Move()
    {

    }

    public virtual void Die()
    {
        Death?.Invoke();
        Destroy(gameObject);
    }

    public abstract void Notify(Subject subject);
}

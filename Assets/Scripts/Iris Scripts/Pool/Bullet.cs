using System.Collections;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] Sprite greenSprite;
    [SerializeField] Sprite blueSprite;
    [SerializeField] Sprite redSprite;
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] Rigidbody2D rb;
    PlayerMovement player;
    Vector2 movementDir;
    float moveSpeed = 18f;
    float lifeTime = 3.0f;

    void Start()
    {
        if (sprite == null)
        {
            sprite = GetComponent<SpriteRenderer>();
        }
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
        Despawn();
    }

    public void SetPlayerReference(PlayerMovement playerRef)
    {
        player = playerRef;
    }

    public void Spawn(Color colour)
    {
        gameObject.SetActive(true);
        transform.position = player.transform.position;
        if (colour == Color.red)
        {
            sprite.sprite = redSprite;
        }
        else if (colour == Color.green)
        {
            sprite.sprite = greenSprite;
        }
        else if (colour == Color.blue)
        {
            sprite.sprite = blueSprite;
        }
        movementDir = player.facingDir;
        rb.linearVelocity = movementDir * moveSpeed;
        StartCoroutine(DestroySoon());
    }

    public void Despawn()
    {
        StopCoroutine(DestroySoon());
        gameObject.SetActive(false);
        rb.linearVelocity = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            collision.GetComponent<Enemy>().Die();
        }
    }

    IEnumerator DestroySoon()
    {
        yield return new WaitForSeconds(lifeTime);
        Despawn();
    }
}

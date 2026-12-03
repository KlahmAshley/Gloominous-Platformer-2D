using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] public float moveSpeed = 5f;
    [SerializeField] public float jumpForce = 12f;
    [SerializeField] Transform groundCheck;
    [SerializeField] float groundCheckRadius = 0.12f;
    [SerializeField] InputReader inputReader;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] float deathBarrierY = -6f;
    [SerializeField] OrbCollision skinColour;
    public static event Action<string> OnColourChanged;
    public static event Action healthChanged;
    Rigidbody2D rb;
    BulletSpawner gun;
    float horizontalInput;
    int hp = 1;
    public Vector2 facingDir = Vector2.right;

    public Animator animator;




    //Ashley Changes: Adding my Audio references and calls, I am going to create a seoerate script to handle orb counter + scene changing for cleaner code!
    public AudioSource deathSound;
    public AudioSource jumpSound;


    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        gun = GetComponent<BulletSpawner>();
    }

    void Start()
    {
        animator.SetBool("IsIdle", true);
        animator.SetBool("IsWalk", false);
        animator.SetBool("IsJump", false);
        AudioManager audioManager = Object.FindFirstObjectByType<AudioManager>().GetComponent<AudioManager>();
        deathSound = audioManager.deathSound;
        jumpSound = audioManager.jumpSound;
    }

    void Update()
    {
        //if (inputReader.inputData.jumpPressed)
        //{
        //    ExecuteJump();
        //}
        if (transform.position.y < deathBarrierY)
        {
            Die();
        }
    }

    void FixedUpdate()
    {
        if (!IsGrounded())
        {
            animator.SetBool("IsIdle", false);
            animator.SetBool("IsWalk", false);
            animator.SetBool("IsJump", true);
        }
        else
        {
            animator.SetBool("IsJump", false);
        }
        ExecuteWalk(horizontalInput);
    }

    void ExecuteWalk(float moveDir)
    {
        if (moveDir != 0)
        {
            facingDir = new Vector2(moveDir, 0);
            GetComponent<SpriteRenderer>().flipX = moveDir > 0;
        }
        if (moveDir != 0 && IsGrounded())
        {
            animator.SetBool("IsIdle", false);
            animator.SetBool("IsWalk", true);
            animator.SetBool("IsJump", false);
        }
        else if(moveDir == 0 && IsGrounded())
        {
            animator.SetBool("IsIdle", true);
            animator.SetBool("IsWalk", false);
            animator.SetBool("IsJump", false);
        }

        Vector2 velocity = rb.linearVelocity;
        velocity.x = moveDir * moveSpeed;
        rb.linearVelocity = velocity;
    

    }
    public void SetHorizontal(float dir)
    {
        horizontalInput = dir;
    }
    public void ExecuteJump()
    {
        if (IsGrounded())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            AudioManager.Instance.PlaySound(jumpSound);
            animator.SetBool("IsJump", true);
            animator.SetBool("IsWalk", false);
            animator.SetBool("IsIdle", false);

        }
    }

    public void ExecuteShoot()
    {
        if (skinColour.characterColor != Color.white)
        {
            gun.Shoot(skinColour.characterColor);
            skinColour.characterColor = Color.white;
            skinColour.SetColour(Color.white);
            OnColourChanged.Invoke("White");
        }
    }

    bool IsGrounded()
    {
        return Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer) != null;
    }

    public void ChangeHealth(int change)
    {
        if (hp <= 0)
        {
            Die();
        }
        else
        {
            hp += change;
            if (hp <= 0)
            {
                Die();
            }
            GetComponent<Transform>().localScale = Vector3.one * (hp*0.25f + 0.75f);
        }
        if (change < 0)
        {
            healthChanged.Invoke();
        }
    }

    public void Die()
    {
        Object.FindFirstObjectByType<SceneChanger>().GetComponent<SceneChanger>().LoadReplayScene();
        AudioManager.Instance.PlaySound(deathSound);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            ChangeHealth(-1);
        }
    }
}
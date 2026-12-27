using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float jumpForce = 7f;
    public GameManager gameManager;

    [Header("Audio")]
    public AudioClip jumpSound;
    public AudioClip gameOverSound;

    [Header("Animation Sprites")]
    public Sprite walkSprite1;
    public Sprite walkSprite2;
    public Sprite jumpSprite;
    public Sprite hurtSprite;
    public float walkAnimSpeed = 0.15f;

    private Rigidbody2D rb;
    private AudioSource audioSource;
    private SpriteRenderer spriteRenderer;
    private bool isGrounded;
    private bool isHurt;
    private float animTimer;
    private bool useFirstWalkSprite;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (isHurt) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            audioSource.PlayOneShot(jumpSound);
        }

        UpdateAnimation();
    }

    void UpdateAnimation()
    {
        if (!isGrounded)
        {
            spriteRenderer.sprite = jumpSprite;
            return;
        }

        animTimer += Time.deltaTime;
        if (animTimer >= walkAnimSpeed)
        {
            animTimer = 0f;
            useFirstWalkSprite = !useFirstWalkSprite;
            spriteRenderer.sprite = useFirstWalkSprite ? walkSprite1 : walkSprite2;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            isHurt = true;
            spriteRenderer.sprite = hurtSprite;
            audioSource.PlayOneShot(gameOverSound);
            gameManager.TriggerGameOver();
        }
    }
}
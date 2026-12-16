
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 12f;
    public float climbSpeed = 4f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float horizontal;
    private float vertical;
    private float normalGravity;

    private bool isRunning;
    private bool isGrounded;
    private bool jumpRequested;
    private bool nearLadder;
    private bool isClimbing;

    Collider2D body, deck;
    public void ResetMotion()
    {
        nearLadder = isClimbing = isGrounded = jumpRequested = false;
        rb.gravityScale = normalGravity;
        if (deck) Physics2D.IgnoreCollision(body, deck, false);
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        normalGravity = rb.gravityScale;
        body = GetComponent<Collider2D>();
        deck = GameObject.Find("Platform02").GetComponent<Collider2D>();
    }

    void Update()
    {
        if (GameManager.Instance.Stopped) return;
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");

        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (nearLadder && Mathf.Abs(vertical) > 0.1f)
        {
            isClimbing = true;
        }

        if (Input.GetKeyDown(KeyCode.Space) &&
            (isGrounded || isClimbing))
        {
            jumpRequested = true;
        }

        UpdateAnimations();
        UpdateDirection();
    }

    void FixedUpdate()
    {
        if (deck && isClimbing && vertical > 0 && body.bounds.min.y >= deck.bounds.max.y)
        {
            isClimbing = false;
            nearLadder = false;
            rb.linearVelocity = Vector2.zero;
        }
        if (deck) Physics2D.IgnoreCollision(body, deck, isClimbing || body.bounds.center.y < deck.bounds.max.y && rb.linearVelocity.y > 0);
        float speed = isRunning ? runSpeed : walkSpeed;

        if (jumpRequested)
        {
            isClimbing = false;
            isGrounded = false;
            rb.gravityScale = normalGravity;

            rb.linearVelocity = new Vector2(
                horizontal * speed,
                jumpForce
            );

            GameManager.Instance.Sound("Salto");
            jumpRequested = false;
            return;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0f;

            rb.linearVelocity = new Vector2(
                horizontal * walkSpeed,
                vertical * climbSpeed
            );
        }
        else
        {
            rb.gravityScale = normalGravity;

            rb.linearVelocity = new Vector2(
                horizontal * speed,
                rb.linearVelocity.y
            );
        }
    }

    void UpdateAnimations()
    {
        animator.SetFloat(
            "Speed",
            Mathf.Abs(rb.linearVelocity.x)
        );

        animator.SetFloat(
            "VerticalSpeed",
            rb.linearVelocity.y
        );

        animator.SetBool(
            "IsGrounded",
            isGrounded
        );

        animator.SetBool(
            "IsClimbing",
            isClimbing
        );

        if (isClimbing)
        {
            animator.speed = Mathf.Abs(vertical) > 0.1f
                ? 1f : 0f;
        }
        else if (isGrounded && Mathf.Abs(horizontal) > 0.1f)
        {
            animator.speed = isRunning ? 1.5f : 1f;
        }
        else
        {
            animator.speed = 1f;
        }
    }

    void UpdateDirection()
    {
        if (horizontal > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontal < 0)
        {
            spriteRenderer.flipX = true;
        }
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                isGrounded = true;
            }
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        isGrounded = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            nearLadder = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Ladder"))
        {
            nearLadder = false;
            isClimbing = false;
            rb.gravityScale = normalGravity;
        }
    }
}




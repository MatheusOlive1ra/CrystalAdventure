
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private Vector3 respawnPosition;
    private Rigidbody2D rb;
    private Animator animator;

    public float fallLimit = -7f;

    void Start()
    {
        respawnPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (transform.position.y < fallLimit)
        {
            TakeDamage();
        }
    }

    float safeUntil;
    public void TakeDamage()
    {
        if (Time.time < safeUntil || GameManager.Instance.Stopped) return;
        safeUntil = Time.time + 1f;
        animator.speed = 1f;
        animator.SetTrigger("Hit");

        GameManager.Instance.LoseLife();

        rb.position = respawnPosition;
        GetComponent<PlayerMovement>().ResetMotion();

        rb.linearVelocity = Vector2.zero;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hazard"))
        {
            TakeDamage();
        }
    }
}


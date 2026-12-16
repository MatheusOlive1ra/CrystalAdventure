
using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 2f;
    public float patrolDistance = 2f;

    private Rigidbody2D rb;
    private float startX;
    private int direction = 1;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = rb.position.x;
    }

    void FixedUpdate()
    {
        float targetX = startX +
                        patrolDistance * direction;

        float nextX = Mathf.MoveTowards(
            rb.position.x,
            targetX,
            speed * Time.fixedDeltaTime
        );

        rb.MovePosition(
            new Vector2(nextX, rb.position.y)
        );

        if (Mathf.Abs(nextX - targetX) < 0.01f)
        {
            direction *= -1;
        }
    }
}

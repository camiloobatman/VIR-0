using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;

    [Header("Health")]
    public float health = 3f;

    [Header("Damage")]
    public int damage = 2;
    public float hitCooldown = 1f;

    [Header("Patrol")]
    public Transform wallCheck;
    public LayerMask groundLayer;

    public float groundRayDist = 1.5f;
    public float forwardOffset = 1.2f;

    private Rigidbody2D rb;

    private bool facingRight = true;

    private float flipTimer = 0.5f;
    private float lastFlipTime;

    private float lastHitTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        rb.linearVelocity = new Vector2(
            transform.right.x * speed,
            rb.linearVelocity.y
        );

        if (
            wallCheck != null &&
            Time.time > lastFlipTime + flipTimer
        )
        {
            Vector2 checkPosition =
                (Vector2)wallCheck.position +
                (Vector2)transform.right * forwardOffset;

            RaycastHit2D groundHit =
                Physics2D.Raycast(
                    checkPosition,
                    Vector2.down,
                    groundRayDist,
                    groundLayer
                );

            RaycastHit2D wallHit =
                Physics2D.Raycast(
                    checkPosition,
                    transform.right,
                    0.2f,
                    groundLayer
                );

            if (
                wallHit.collider != null ||
                groundHit.collider == null
            )
            {
                Flip();
            }
        }
    }

    void Flip()
    {
        lastFlipTime = Time.time;

        facingRight = !facingRight;

        transform.rotation = Quaternion.Euler(
            0,
            facingRight ? 0 : 180,
            0
        );
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
    }

    // =========================
    // DAÑO AL PLAYER
    // =========================

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < lastHitTime + hitCooldown)
            return;

        Player player =
            collision.collider.GetComponentInParent<Player>();

        if (player != null)
        {
            player.TakeDamage(
                damage,
                transform.position
            );

            lastHitTime = Time.time;
        }
    }
}
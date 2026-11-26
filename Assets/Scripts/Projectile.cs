using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed = 15f;
    public float lifeTime = 2f;
    public float damage = 1f;

    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public void SetDirection(Vector2 dir)
    {
        // Mover el proyectil
        rb.linearVelocity = dir.normalized * speed;

        // Voltear el sprite según la dirección
        if (sr != null)
        {
            sr.flipX = dir.x < 0;
        }

        // Destruir después de un tiempo
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignorar al jugador
        if (collision.CompareTag("Player"))
            return;

        // Hacer daño al enemigo
        EnemyPatrol enemy = collision.GetComponent<EnemyPatrol>();

        if (enemy != null)
        {
            enemy.TakeDamage(damage);

            Debug.Log("Proyectil dañó a: " + collision.name);
        }

        // Destruir el proyectil al impactar
        Destroy(gameObject);
    }
}
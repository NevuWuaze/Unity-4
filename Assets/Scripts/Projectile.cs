using UnityEngine;

public class Projectile : MonoBehaviour
{
    public int damage = 5;
    public float speed = 5f;
    public Vector2 direction;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = direction * speed;
        }
    }

    void OnBecameInvisible()
    {
        // Destroy projectile when it goes off screen
        Destroy(gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Destroy on collision with anything
        Destroy(gameObject);
    }
}

using UnityEngine;

public class Projectile2D : MonoBehaviour
{
    public float speed = 10f;
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        rb2d.linearVelocity = Vector2.up * speed;
    }
}
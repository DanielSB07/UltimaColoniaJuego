using UnityEngine;

public class AnimalMove2D : MonoBehaviour
{
    public float speed = 3f;
    private Rigidbody2D rb2d;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        float extraSpeed = 0f;
        if (GameManager.Instance != null)
        {
            //velocidad por cada punto (70 puntos = +2.5 de velocidad)
            extraSpeed = GameManager.Instance.Score * 0.07f;
        }
        rb2d.linearVelocity = Vector2.down * (speed + extraSpeed);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
        {
            rb2d.linearVelocity = Vector2.zero;
        }
    }
}
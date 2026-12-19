using UnityEngine;

public class Enemy2D : MonoBehaviour
{
    [Header("Configuración del Enemigo")]
    public float speed = 5f;
    public int scoreValue = 10;
    public float bottomLimit = -6f;

    [Header("Audio")]
    public AudioClip explosionSound;

    private void Update()
    {

        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;
        transform.Translate(Vector3.down * speed * Time.deltaTime);
        if (transform.position.y < bottomLimit)
        {
            GameManager.Instance.LoseLife();
            Destroy(gameObject);
        }
    }

    //colisiones mediante Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Projectile"))
        {
            GameManager.Instance.AddScore(scoreValue);

            if (explosionSound != null)
            {
                AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);
            }

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}
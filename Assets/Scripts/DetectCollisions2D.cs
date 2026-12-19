using UnityEngine;

public class DetectCollisions2D : MonoBehaviour
{
    [Header("Mejoras (Puntaje y Audio)")]
    public int scoreValue = 10;
    public AudioClip explosionSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Projectile"))
        {
            //sumar puntos y reproducir sonido antes de destruir
            if (GameManager.Instance != null) GameManager.Instance.AddScore(scoreValue);
            if (explosionSound != null) AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            //quitar vida si choca con la nave
            if (GameManager.Instance != null) GameManager.Instance.LoseLife();
            if (explosionSound != null) AudioSource.PlayClipAtPoint(explosionSound, Camera.main.transform.position);

            Destroy(gameObject);
        }
    }
}
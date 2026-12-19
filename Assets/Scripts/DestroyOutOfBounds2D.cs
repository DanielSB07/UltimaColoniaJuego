using UnityEngine;

public class DestroyOutOfBounds2D : MonoBehaviour
{
    public bool reportGameOver = false;
    private float topLimit;
    private float bottomLimit;

    void Start()
    {
        float cameraHeight = Camera.main.orthographicSize;
        float camPosY = Camera.main.transform.position.y;

        // Ajustamos los límites de la guía sumando la posición de la cámara
        topLimit = cameraHeight + camPosY + 1f;
        bottomLimit = -cameraHeight + camPosY - 1f;
    }

    void Update()
    {
        if (transform.position.y > topLimit)
        {
            Destroy(gameObject);
        }
        else if (transform.position.y < bottomLimit)
        {
            if (reportGameOver)
            {
                // En lugar de Debug.Log, restamos una vida al jugador
                if (GameManager.Instance != null) GameManager.Instance.LoseLife();
            }
            Destroy(gameObject);
        }
    }
}
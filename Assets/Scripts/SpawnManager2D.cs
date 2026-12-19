using UnityEngine;

public class SpawnManager2D : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    public float startDelay = 2f;
    public float spawnInterval = 1.5f;

    private float spawnRangeX;
    private float spawnPosY;
    private float camPosX;

    void Start()
    {
        float cameraHeight = Camera.main.orthographicSize;
        float cameraWidth = cameraHeight * Camera.main.aspect;

        spawnRangeX = cameraWidth - 0.6f;

        camPosX = Camera.main.transform.position.x;
        spawnPosY = cameraHeight + Camera.main.transform.position.y + 1f;
        InvokeRepeating(nameof(SpawnRandomAnimal), startDelay, spawnInterval);
    }

    void SpawnRandomAnimal()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        // Selecciona un objetivo aleatorio del Array
        int animalIndex = Random.Range(0, animalPrefabs.Length);

        Vector2 spawnPosition = new Vector2(
            Random.Range(camPosX - spawnRangeX, camPosX + spawnRangeX),
            spawnPosY
        );
        Instantiate(animalPrefabs[animalIndex], spawnPosition, Quaternion.identity);
    }
}
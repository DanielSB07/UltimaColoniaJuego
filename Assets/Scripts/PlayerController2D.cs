using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController2D : MonoBehaviour
{
    public float speed = 8f;
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public InputAction moveAction;
    public InputAction fireAction;

    [Header("Mejora: Audio")]
    public AudioClip shootSound;
    private AudioSource audioSource;

    private Rigidbody2D rb2d;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private float horizontalInput;
    private float halfWidth;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        halfWidth = spriteRenderer.bounds.extents.x;

        audioSource = GetComponent<AudioSource>();

        moveAction.Enable();
        fireAction.Enable();
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        horizontalInput = moveAction.ReadValue<float>();

        if (fireAction.WasPressedThisFrame())
        {
            Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
            if (shootSound != null) audioSource.PlayOneShot(shootSound);
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        Vector2 position = rb2d.position;
        position.x += horizontalInput * speed * Time.fixedDeltaTime;

        float cameraHeight = mainCamera.orthographicSize;
        float cameraWidth = cameraHeight * mainCamera.aspect;

        position.x = Mathf.Clamp(
            position.x,
            -cameraWidth + halfWidth,
            cameraWidth - halfWidth
        );

        rb2d.MovePosition(position);
    }

    void OnDisable()
    {
        moveAction.Disable();
        fireAction.Disable();
    }
}
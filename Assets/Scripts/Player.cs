using UnityEngine;

public class Player : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    
    [Header("Settings")]
    public Sprite[] sprites;
    public float strength = 5f;
    public float gravity = -9.81f;

    private Vector3 direction;
    private int spriteIndex;

    private void Awake()
    {
        // Find the SpriteRenderer on this object
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        // Start the animation loop (0.15 seconds per frame)
        InvokeRepeating(nameof(AnimateSprite), 0.15f, 0.15f);
    }
    private void OnEnable()
    {
        Vector3 position = transform.position;
        position.y = 0f;
        transform.position =  position;
        direction = Vector3.zero;
    }
    private void Update()
    {
        // Check for Space bar or Mouse Click or Screen Touch
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0)) {
            direction = Vector3.up * strength;
        }

        // Apply gravity to the direction over time
        direction.y += gravity * Time.deltaTime;
        
        // Move the bird based on the direction
        transform.position += direction * Time.deltaTime;
    }

    private void AnimateSprite()
    {
        spriteIndex++;

        if (spriteIndex >= sprites.Length) {
            spriteIndex = 0;
        }

        if (spriteIndex < sprites.Length && sprites[spriteIndex] != null) {
            spriteRenderer.sprite = sprites[spriteIndex];
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Obstacle")) {
            // Find the GameManager and trigger GameOver
            FindObjectOfType<GameManager>().GameOver();
        } else if (other.gameObject.CompareTag("Scoring")) {
            // Find the GameManager and increase score
            FindObjectOfType<GameManager>().IncreaseScore();
        }
    }
}
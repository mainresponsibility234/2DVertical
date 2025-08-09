using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Obstacle Properties")]
    public float speed = 5f;
    public int damage = 1;
    public bool isDestructible = false;
    public int health = 1;
    
    [Header("Visual Effects")]
    public Color obstacleColor = Color.red;
    public bool rotate = false;
    public float rotationSpeed = 90f;
    
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            spriteRenderer.color = obstacleColor;
        }
        
        // Add movement component if not present
        if (GetComponent<ObstacleMovement>() == null)
        {
            ObstacleMovement movement = gameObject.AddComponent<ObstacleMovement>();
            movement.speed = speed;
        }
    }
    
    void Update()
    {
        if (rotate)
        {
            transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Handle player collision
            PlayerController player = other.GetComponent<PlayerController>();
            if (player != null)
            {
                // Trigger game over
                GameManager.Instance.GameOver();
            }
        }
    }
    
    public void TakeDamage(int damageAmount)
    {
        if (!isDestructible) return;
        
        health -= damageAmount;
        if (health <= 0)
        {
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float horizontalSpeed = 8f;
    
    [Header("Boundaries")]
    public float horizontalBoundary = 8f;
    
    private Rigidbody2D rb;
    private bool isGameActive = true;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        
        // Set gravity to 0 for top-down movement
        rb.gravityScale = 0f;
    }
    
    void Update()
    {
        if (!isGameActive) return;
        
        HandleInput();
    }
    
    void HandleInput()
    {
        // Horizontal movement (left/right)
        float horizontalInput = Input.GetAxis("Horizontal");
        Vector3 horizontalMovement = Vector3.right * horizontalInput * horizontalSpeed * Time.deltaTime;
        
        // Vertical movement (always moving up)
        Vector3 verticalMovement = Vector3.up * moveSpeed * Time.deltaTime;
        
        // Combine movements
        Vector3 totalMovement = horizontalMovement + verticalMovement;
        
        // Apply movement
        transform.Translate(totalMovement);
        
        // Clamp horizontal position
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, -horizontalBoundary, horizontalBoundary);
        transform.position = clampedPosition;
    }
    
    public void SetGameActive(bool active)
    {
        isGameActive = active;
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Obstacle"))
        {
            GameManager.Instance.GameOver();
        }
        else if (other.CompareTag("Collectible"))
        {
            GameManager.Instance.AddScore(10);
            Destroy(other.gameObject);
        }
    }
}

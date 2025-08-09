using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int pointValue = 10;
    public float rotationSpeed = 90f;
    
    void Update()
    {
        // Rotate the collectible for visual appeal
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore(pointValue);
            Destroy(gameObject);
        }
    }
}

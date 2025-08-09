using UnityEngine;

public class ObstacleMovement : MonoBehaviour
{
    public float speed = 5f;
    
    void Update()
    {
        // Move obstacle upward (towards player)
        transform.Translate(Vector3.up * speed * Time.deltaTime);
        
        // Destroy if it goes too far up
        if (transform.position.y > 15f)
        {
            Destroy(gameObject);
        }
    }
}

using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    public float scrollSpeed = 2f;
    public float resetPosition = -20f;
    public float startPosition = 20f;
    
    void Update()
    {
        // Move background downward to create upward movement illusion
        transform.Translate(Vector3.down * scrollSpeed * Time.deltaTime);
        
        // Reset position when background goes off screen
        if (transform.position.y <= resetPosition)
        {
            Vector3 resetPos = transform.position;
            resetPos.y = startPosition;
            transform.position = resetPos;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    [Header("UI References")]
    public Text scoreText;
    public Text gameOverText;
    public Button restartButton;
    
    [Header("Game Settings")]
    public float spawnRate = 2f;
    public float gameSpeed = 5f;
    
    private int score = 0;
    private bool isGameActive = false;
    private float nextSpawnTime;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        StartGame();
    }
    
    void Update()
    {
        if (isGameActive)
        {
            HandleSpawning();
        }
    }
    
    void HandleSpawning()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnObstacle();
            nextSpawnTime = Time.time + spawnRate;
        }
    }
    
    void SpawnObstacle()
    {
        // Create obstacle at random horizontal position
        float randomX = Random.Range(-8f, 8f);
        Vector3 spawnPosition = new Vector3(randomX, -12f, 0f);
        
        // Create a simple obstacle (you can replace this with prefabs later)
        GameObject obstacle = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obstacle.transform.position = spawnPosition;
        obstacle.transform.localScale = new Vector3(2f, 2f, 1f);
        obstacle.tag = "Obstacle";
        
        // Add obstacle movement script
        ObstacleMovement obstacleScript = obstacle.AddComponent<ObstacleMovement>();
        obstacleScript.speed = gameSpeed;
        
        // Add collider and set as trigger
        Collider2D col = obstacle.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        
        // Destroy after some time
        Destroy(obstacle, 15f);
    }
    
    public void StartGame()
    {
        isGameActive = true;
        score = 0;
        UpdateScoreUI();
        
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(false);
        if (restartButton != null)
            restartButton.gameObject.SetActive(false);
    }
    
    public void GameOver()
    {
        isGameActive = false;
        
        if (gameOverText != null)
            gameOverText.gameObject.SetActive(true);
        if (restartButton != null)
            restartButton.gameObject.SetActive(true);
            
        // Stop player movement
        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.SetGameActive(false);
        }
    }
    
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreUI();
    }
    
    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score.ToString();
        }
    }
    
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public bool IsGameActive()
    {
        return isGameActive;
    }
}

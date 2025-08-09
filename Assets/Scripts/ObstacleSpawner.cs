using UnityEngine;
using System.Collections.Generic;

public class ObstacleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class ObstacleType
    {
        public GameObject prefab;
        public float spawnChance = 1f;
        public float minSpawnY = -12f;
        public float maxSpawnY = -8f;
    }
    
    [Header("Spawn Settings")]
    public List<ObstacleType> obstacleTypes;
    public float spawnRate = 2f;
    public float horizontalBoundary = 8f;
    
    [Header("Difficulty")]
    public float difficultyIncreaseRate = 0.1f;
    public float maxSpawnRate = 0.5f;
    
    private float nextSpawnTime;
    private float currentSpawnRate;
    
    void Start()
    {
        currentSpawnRate = spawnRate;
        nextSpawnTime = Time.time + currentSpawnRate;
    }
    
    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnObstacle();
            nextSpawnTime = Time.time + currentSpawnRate;
            
            // Increase difficulty over time
            IncreaseDifficulty();
        }
    }
    
    void SpawnObstacle()
    {
        if (obstacleTypes.Count == 0) return;
        
        // Select random obstacle type based on spawn chance
        ObstacleType selectedType = SelectRandomObstacleType();
        if (selectedType == null) return;
        
        // Random position
        float randomX = Random.Range(-horizontalBoundary, horizontalBoundary);
        float randomY = Random.Range(selectedType.minSpawnY, selectedType.maxSpawnY);
        Vector3 spawnPosition = new Vector3(randomX, randomY, 0f);
        
        // Spawn obstacle
        GameObject obstacle = Instantiate(selectedType.prefab, spawnPosition, Quaternion.identity);
        obstacle.tag = "Obstacle";
        
        // Add movement script if not present
        if (obstacle.GetComponent<ObstacleMovement>() == null)
        {
            ObstacleMovement movement = obstacle.AddComponent<ObstacleMovement>();
            movement.speed = GameManager.Instance.gameSpeed;
        }
        
        // Destroy after some time
        Destroy(obstacle, 15f);
    }
    
    ObstacleType SelectRandomObstacleType()
    {
        float totalChance = 0f;
        foreach (ObstacleType type in obstacleTypes)
        {
            totalChance += type.spawnChance;
        }
        
        float randomValue = Random.Range(0f, totalChance);
        float currentChance = 0f;
        
        foreach (ObstacleType type in obstacleTypes)
        {
            currentChance += type.spawnChance;
            if (randomValue <= currentChance)
            {
                return type;
            }
        }
        
        return obstacleTypes[0]; // Fallback
    }
    
    void IncreaseDifficulty()
    {
        currentSpawnRate = Mathf.Max(maxSpawnRate, currentSpawnRate - difficultyIncreaseRate * Time.deltaTime);
    }
}

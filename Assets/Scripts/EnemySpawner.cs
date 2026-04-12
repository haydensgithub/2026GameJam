using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    // Enemy type prefabs
    public GameObject genericPrefab;
    public GameObject dronePrefab;
    public GameObject brutePrefab;

    // Player brain reference
    public PlayerBrain playerBrain;

    // Spawn radius min and max
    public float minSpawnRadius = 10f;
    public float maxSpawnRadius = 20f;

    // Spawn Rates
    public float initialSpawnTime = 6f;
    public float minSpawnTime = 1f;

    [Header("Difficulty Scaling")]
    // Every 5 kills spawn rate increases
    public int killsPerDifficultyIncrease = 5;
    // How much the spawn time decreases for difficulty increase
    public float spawnTimeDecreaseAmount = 0.5f;

    [Header("Enemy Cap")]
    public int maxEnemies = 10;

    // Spawn chances for each enemy type
    public int genericSpawnChance = 5;
    public int droneSpawnChance = 3;
    public int bruteSpawnChance = 2;

    private float currentSpawnTime;
    private Transform playerTransform;
    private int lastKillCount = 0;

    void Start()
    {
        currentSpawnTime = initialSpawnTime;
        PlayerBrain brain = FindFirstObjectByType<PlayerBrain>();
        if (brain != null) playerTransform = brain.transform;

        StartCoroutine(SpawnEnemies());
    }

    void Update()
    {
        if (Score.Instance != null)
        {
            int currentKills = Score.Instance.GetKills();

            while (currentKills >= lastKillCount + killsPerDifficultyIncrease)
            {
                IncreaseDifficulty();
                lastKillCount += killsPerDifficultyIncrease;
            }
            print(currentSpawnTime);
        }
    }

    // Decreases spawn time each time kill threshold is reached
    void IncreaseDifficulty()
    {
        currentSpawnTime -= spawnTimeDecreaseAmount;
        currentSpawnTime = Mathf.Max(currentSpawnTime, minSpawnTime);
        Debug.Log("Difficulty increased! Spawn time: " + currentSpawnTime);
    }

    // Waits between spawns and checks enemy cap before spawning
    IEnumerator SpawnEnemies()
    {
        while (true)
        {
            yield return new WaitForSeconds(currentSpawnTime);

            if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxEnemies)
            {
                SpawnEnemy();
            }
        }
    }

    // Picks a random enemy prefab based on spawn chances and spawns it
    void SpawnEnemy()
    {
        if (playerTransform == null) return;

        Vector3 spawnPosition = GetRandomPointAroundPlayer();
        GameObject prefabToSpawn = PickEnemyPrefab();

        if (prefabToSpawn != null)
        {
            GameObject spawnedEnemy = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

            EnemyBrain brain = spawnedEnemy.GetComponent<EnemyBrain>();
            if (brain != null)
            {
                brain.Player = playerBrain;
            }
        }
    }

    // Spawn chance random selection for enemy type
    GameObject PickEnemyPrefab()
    {
        int totalSpawnChance = genericSpawnChance + droneSpawnChance + bruteSpawnChance;
        int roll = Random.Range(0, totalSpawnChance);

        if (roll < genericSpawnChance) return genericPrefab;
        else if (roll < genericSpawnChance + droneSpawnChance) return dronePrefab;
        else return brutePrefab;
    }

    // Gets a random position in a ring around the player
    Vector3 GetRandomPointAroundPlayer()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
        float distance = Random.Range(minSpawnRadius, maxSpawnRadius);

        Vector3 offset = new Vector3(
            Mathf.Cos(angle) * distance,
            0f,
            Mathf.Sin(angle) * distance
        );

        return playerTransform.position + offset;
    }
}




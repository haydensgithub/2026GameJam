using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
  public GameObject genericPrefab;
  public GameObject dronePrefab;
  public GameObject brutePrefab;

  public float minSpawnRadius = 10f;
  public float maxSpawnRadius = 20f;

  public float initialSpawnTime = 8f;
  public float minSpawnTime = 2f;
  public float spawnRateIncrease = 0.02f;

  public int maxEnemies = 10;

  private float currentSpawnTime;
  private Transform playerTransform;

  void Start()
  {
    currentSpawnTime = initialSpawnTime;
    PlayerBrain brain = FindFirstObjectByType<PlayerBrain>();
    if (brain != null) playerTransform = brain.transform;

    StartCoroutine(SpawnEnemies());
  }

  // Gradually increases spawn rate over time down to the minimum
  void Update()
  {
    currentSpawnTime -= spawnRateIncrease * Time.deltaTime;
    currentSpawnTime = Mathf.Max(currentSpawnTime, minSpawnTime);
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

  // Picks a random enemy type based on weighted chance and spawns it
  void SpawnEnemy()
  {
    if (playerTransform == null) return;

    Vector3 spawnPosition = GetRandomPointAroundPlayer();
    GameObject prefabToSpawn = PickEnemyPrefab();

    if (prefabToSpawn != null)
    {
      Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
    }
  }

  // Returns a prefab based on weighted probability: 50% Generic, 30% Drone, 20% Brute for now.
  GameObject PickEnemyPrefab()
  {
    float roll = Random.Range(0f, 100f);

    if (roll < 50f)
    {
      return genericPrefab;
    }
    else if (roll < 80f)
    {
      return dronePrefab;
    }
    else
    {
      return brutePrefab;
    }
  }

  // Gets a random position in a ring around the player to spawn the enemy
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




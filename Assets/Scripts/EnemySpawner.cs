using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
  public GameObject enemyPrefab;

  public float minSpawnRadius = 10f;
  public float maxSpawnRadius = 20f;

  public float initialSpawnTime = 8f;   // Start slow
  public float minSpawnTime = 2f;        // Never faster than this
  public float spawnRateIncrease = 0.02f; // Increase rate very gradually

  public int maxEnemies = 10;            // Enemy cap

  private float currentSpawnTime;
  private Transform playerTransform;

  void Start()
  {
    currentSpawnTime = initialSpawnTime;
    PlayerBrain brain = FindFirstObjectByType<PlayerBrain>();
    if (brain != null) playerTransform = brain.transform;

    StartCoroutine(SpawnEnemies());
  }

  void Update()
  {
    currentSpawnTime -= spawnRateIncrease * Time.deltaTime;
    currentSpawnTime = Mathf.Max(currentSpawnTime, minSpawnTime);
  }

  IEnumerator SpawnEnemies()
  {
    while (true)
    {
      yield return new WaitForSeconds(currentSpawnTime);

      // Only spawn if under the cap
      if (GameObject.FindGameObjectsWithTag("Enemy").Length < maxEnemies)
      {
        SpawnEnemy();
      }
    }
  }

  void SpawnEnemy()
  {
    if (playerTransform == null) return;
    Vector3 spawnPosition = GetRandomPointAroundPlayer();
    Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
  }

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




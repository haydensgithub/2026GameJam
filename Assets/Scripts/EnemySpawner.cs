using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
	public GameObject enemyPrefab;
	public float spawnRadius = 10f;

	public float minSpawnTime = 1f;
	public float maxSpawnTime = 3f;

	public CircleCollider2D circleCollider2D;

	void Start()
	{
		StartCoroutine(SpawnEnemies());
	}

	IEnumerator SpawnEnemies()
	{
		while (true)
		{
			float waitTime = Random.Range(minSpawnTime, maxSpawnTime);
			yield return new WaitForSeconds(waitTime);

			SpawnEnemy();
		}
	}

	void SpawnEnemy()
	{
		Vector3 spawnPosition = GetRandomPoint();
		Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
	}

	Vector3 GetRandomPoint()
	{
		float radius = spawnRadius;
		if (circleCollider2D != null)
			radius = circleCollider2D.radius * transform.localScale.x;

		Vector3 spawnPosition = new Vector3(
		Random.Range(circleCollider2D.bounds.min.x, circleCollider2D.bounds.min.x),
		Random.Range(circleCollider2D.bounds.min.y, circleCollider2D.bounds.max.y),
		0
		);

		return spawnPosition;
	}
}



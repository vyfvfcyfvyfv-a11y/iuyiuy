using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public int enemiesPerWave = 5;
    public float spawnInterval = 0.5f;
    public float timeBetweenWaves = 4f;
    public float spawnRadius = 20f;
    public float minSpawnDistanceFromPlayer = 12f;

    public Transform player;

    private int currentWave;
    private int enemiesAlive;
    private int enemiesLeftToSpawn;
    private bool isSpawning;

    void Start()
    {
        currentWave = 0;
        StartCoroutine(StartNextWave());
    }

    void Update()
    {
        if (isSpawning || enemiesAlive > 0 || enemiesLeftToSpawn > 0)
            return;

        StartCoroutine(StartNextWave());
    }

    System.Collections.IEnumerator StartNextWave()
    {
        isSpawning = true;
        currentWave++;
        HUD.Instance.UpdateWave(currentWave);

        yield return new WaitForSeconds(timeBetweenWaves);

        enemiesLeftToSpawn = enemiesPerWave + (currentWave - 1) * 2;

        while (enemiesLeftToSpawn > 0)
        {
            SpawnEnemy();
            enemiesLeftToSpawn--;
            yield return new WaitForSeconds(spawnInterval);
        }

        isSpawning = false;
    }

    void SpawnEnemy()
    {
        Vector3 spawnPosition;
        do
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            spawnPosition = new Vector3(randomCircle.x, 0f, randomCircle.y);
        }
        while (player != null && Vector3.Distance(spawnPosition, player.position) < minSpawnDistanceFromPlayer);

        GameObject enemy = EnemyPool.Instance.Spawn(enemyPrefab, spawnPosition, Quaternion.identity);
        EnemyHealth health = enemy.GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.maxHealth = 100f + (currentWave - 1) * 15f;
            health.enabled = false;
            health.enabled = true;
        }

        enemiesAlive++;
        WaveTracker tracker = enemy.GetComponent<WaveTracker>();
        if (tracker == null)
            tracker = enemy.AddComponent<WaveTracker>();
        tracker.spawner = this;
    }

    public void NotifyEnemyDeath()
    {
        enemiesAlive--;
    }
}

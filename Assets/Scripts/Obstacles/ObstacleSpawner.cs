using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [System.Serializable]
    public class ObstaclePrefabEntry
    {
        public GameObject prefab;
        public float spawnY;
    }

    [Header("지상 장애물 (울타리, 고양이)")]
    [SerializeField] private ObstaclePrefabEntry[] groundObstacles;

    [Header("공중 장애물 (새)")]
    [SerializeField] private ObstaclePrefabEntry[] airObstacles;

    [Range(0f, 1f)]
    [SerializeField] private float airObstacleChance = 0.3f;

    [SerializeField] private float spawnX = 12f;
    [SerializeField] private float despawnX = -12f;
    [SerializeField] private DifficultyManager difficultyManager;

    private float spawnTimer;

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= difficultyManager.CurrentSpawnInterval)
        {
            spawnTimer = 0f;
            SpawnObstacle();
        }
    }

    private void SpawnObstacle()
    {
        bool spawnAir = airObstacles.Length > 0 && Random.value < airObstacleChance;
        var pool = spawnAir ? airObstacles : groundObstacles;

        if (pool.Length == 0)
            return;

        var entry = pool[Random.Range(0, pool.Length)];
        var instance = Instantiate(entry.prefab, new Vector3(spawnX, entry.spawnY, 0f), Quaternion.identity);

        var obstacle = instance.GetComponent<Obstacle>();
        if (obstacle == null)
            obstacle = instance.AddComponent<Obstacle>();

        obstacle.Init(difficultyManager.CurrentScrollSpeed, despawnX);
    }
}

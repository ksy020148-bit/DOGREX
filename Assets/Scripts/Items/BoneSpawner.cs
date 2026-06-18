using UnityEngine;

public class BoneSpawner : MonoBehaviour
{
    [SerializeField] private GameObject bonePrefab;
    [SerializeField] private float spawnX = 12f;
    [SerializeField] private float despawnX = -12f;
    [SerializeField] private float minY = -1f;
    [SerializeField] private float maxY = 2f;
    [SerializeField] private float minSpawnInterval = 1.5f;
    [SerializeField] private float maxSpawnInterval = 3f;
    [SerializeField] private DifficultyManager difficultyManager;

    private float spawnTimer;
    private float nextSpawnDelay;

    private void Start()
    {
        RollNextSpawnDelay();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            return;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= nextSpawnDelay)
        {
            spawnTimer = 0f;
            RollNextSpawnDelay();
            SpawnBone();
        }
    }

    private void RollNextSpawnDelay()
    {
        nextSpawnDelay = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    private void SpawnBone()
    {
        float y = Random.Range(minY, maxY);
        var instance = Instantiate(bonePrefab, new Vector3(spawnX, y, 0f), Quaternion.identity);

        var bone = instance.GetComponent<Bone>();
        if (bone == null)
            bone = instance.AddComponent<Bone>();

        bone.Init(difficultyManager.CurrentScrollSpeed, despawnX);
    }
}

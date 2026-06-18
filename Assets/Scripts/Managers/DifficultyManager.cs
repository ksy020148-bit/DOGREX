using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    [Header("스크롤 속도")]
    [SerializeField] private float baseScrollSpeed = 4f;
    [SerializeField] private float maxScrollSpeed = 12f;
    [SerializeField] private float speedRampPerSecond = 0.1f;

    [Header("장애물 생성 간격")]
    [SerializeField] private float baseSpawnInterval = 1.6f;
    [SerializeField] private float minSpawnInterval = 0.6f;
    [SerializeField] private float intervalRampPerSecond = 0.01f;

    private float elapsedTime;

    public float CurrentScrollSpeed { get; private set; }
    public float CurrentSpawnInterval { get; private set; }

    private void Awake()
    {
        ResetDifficulty();
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            return;

        elapsedTime += Time.deltaTime;

        CurrentScrollSpeed = Mathf.Min(maxScrollSpeed, baseScrollSpeed + elapsedTime * speedRampPerSecond);
        CurrentSpawnInterval = Mathf.Max(minSpawnInterval, baseSpawnInterval - elapsedTime * intervalRampPerSecond);
    }

    public void ResetDifficulty()
    {
        elapsedTime = 0f;
        CurrentScrollSpeed = baseScrollSpeed;
        CurrentSpawnInterval = baseSpawnInterval;
    }
}

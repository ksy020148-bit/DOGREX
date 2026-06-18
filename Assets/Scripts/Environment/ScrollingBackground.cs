using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    [SerializeField] private float tileWidth = 10f;
    [SerializeField] private DifficultyManager difficultyManager;

    private Transform[] tiles;

    private void Awake()
    {
        tiles = new Transform[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
            tiles[i] = transform.GetChild(i);
    }

    private void Update()
    {
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            return;

        float speed = difficultyManager.CurrentScrollSpeed;
        float totalWidth = tileWidth * tiles.Length;

        foreach (var tile in tiles)
        {
            tile.position += Vector3.left * speed * Time.deltaTime;

            if (tile.position.x <= -tileWidth)
                tile.position += new Vector3(totalWidth, 0f, 0f);
        }
    }
}

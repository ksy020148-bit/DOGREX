using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public GameState CurrentState { get; private set; } = GameState.CharacterSelect;
    public CharacterData SelectedCharacter { get; private set; }

    [Header("References")]
    [SerializeField] private DifficultyManager difficultyManager;

    public System.Action<GameState> OnStateChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void SelectCharacter(CharacterData character)
    {
        SelectedCharacter = character;
    }

    public void StartGame()
    {
        if (SelectedCharacter == null)
        {
            Debug.LogWarning("캐릭터가 선택되지 않았습니다.");
            return;
        }

        ScoreManager.Instance.ResetScore();
        difficultyManager?.ResetDifficulty();
        SetState(GameState.Playing);
    }

    public void GameOver()
    {
        SetState(GameState.GameOver);
        ScoreManager.Instance.SaveHighScoreIfNeeded();
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void SetState(GameState newState)
    {
        CurrentState = newState;
        OnStateChanged?.Invoke(newState);
    }
}

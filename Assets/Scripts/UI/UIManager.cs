using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("패널")]
    [SerializeField] private GameObject characterSelectPanel;
    [SerializeField] private GameObject gameplayPanel;
    [SerializeField] private GameObject gameOverPanel;

    [Header("버튼")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button quitButton;

    [Header("텍스트")]
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private void Start()
    {
        startButton.onClick.AddListener(() => GameManager.Instance.StartGame());
        restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        quitButton.onClick.AddListener(() => GameManager.Instance.QuitGame());

        GameManager.Instance.OnStateChanged += HandleStateChanged;
        ScoreManager.Instance.OnScoreChanged += HandleScoreChanged;

        HandleStateChanged(GameManager.Instance.CurrentState);
        HandleScoreChanged(ScoreManager.Instance.CurrentScore);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnStateChanged -= HandleStateChanged;
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= HandleScoreChanged;
    }

    private void HandleStateChanged(GameState state)
    {
        characterSelectPanel.SetActive(state == GameState.CharacterSelect);
        gameplayPanel.SetActive(state == GameState.Playing);
        gameOverPanel.SetActive(state == GameState.GameOver);

        if (state == GameState.GameOver)
        {
            finalScoreText.text = $"점수: {ScoreManager.Instance.CurrentScore}";
            highScoreText.text = $"최고 점수: {ScoreManager.Instance.HighScore}";
        }
    }

    private void HandleScoreChanged(int score)
    {
        scoreText.text = score.ToString();
    }
}

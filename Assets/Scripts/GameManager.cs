using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Этап 5 (решение). Машина состояний матча: Serve → Playing → GameOver.
/// </summary>
public class GameManager : MonoBehaviour
{
    public enum GameState { Serve, Playing, GameOver }

    [Header("Ссылки")]
    [SerializeField] private BallLauncher ball;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject gameOverPanel;

    public GameState State { get; private set; } = GameState.Serve;

    private void OnEnable()
    {
        GoalZone.OnGoalScored += HandleGoal;
        if (scoreManager != null) scoreManager.OnWin += HandleWin;
    }

    private void OnDisable()
    {
        GoalZone.OnGoalScored -= HandleGoal;
        if (scoreManager != null) scoreManager.OnWin -= HandleWin;
    }

    private void Start()
    {
        StartCoroutine(ServeRoutine());
    }

    private void Update()
    {
        if (State == GameState.GameOver &&
            (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Space)))
        {
            Restart();
        }
    }

    private IEnumerator ServeRoutine()
    {
        State = GameState.Serve;
        yield return new WaitForSeconds(1.5f);
        State = GameState.Playing;
        if (ball != null) ball.ResetAndLaunch();
    }

    private void HandleGoal(int scorerId)
    {
        if (State != GameState.Playing) return;
        StartCoroutine(ServeRoutine());
    }

    private void HandleWin(int winnerId)
    {
        State = GameState.GameOver;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (ball != null) ball.Stop();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}

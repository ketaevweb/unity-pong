using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Этап 5. Оркестратор игры: состояния, подача, победа, рестарт.
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>Состояния матча: подача → игра → конец игры.</summary>
    public enum GameState { Serve, Playing, GameOver }

    [Header("Ссылки (перетащи в инспекторе)")]
    [SerializeField] private BallLauncher ball;
    [SerializeField] private ScoreManager scoreManager;
    [SerializeField] private GameObject gameOverPanel;

    /// <summary>Текущее состояние. Менять извне нельзя — только GameManager.</summary>
    public GameState State { get; private set; } = GameState.Serve;

    // TODO(Этап 5): OnEnable/OnDisable — подпишись и отпишись парой:
    //  GoalZone.OnGoalScored += HandleGoal; scoreManager.OnWin += HandleWin;
    //
    // TODO(Этап 5): Start() — запусти корутину первой подачи: StartCoroutine(ServeRoutine());
    //
    // TODO(Этап 5): ServeRoutine() — корутина:
    //  State = GameState.Serve;
    //  yield return new WaitForSeconds(1.5f);   // пауза перед подачей
    //  State = GameState.Playing;
    //  ball.ResetAndLaunch();
    //
    // TODO(Этап 5): HandleGoal(int scorerId):
    //  - если State != Playing — выйти (защита от двойного срабатывания);
    //  - иначе снова StartCoroutine(ServeRoutine()).
    //
    // TODO(Этап 5): HandleWin(int winnerId):
    //  State = GameState.GameOver; показать gameOverPanel (SetActive(true));
    //  остановить мяч (rb.velocity = Vector2.zero).
    //
    // TODO(Этап 5): в Update() — если State == GameOver и нажата R или Space → Restart():
    //  SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    //
    // Подсказка: корутина — это метод с типом IEnumerator, внутри которого
    // есть yield return. StartCoroutine запускает её «параллельно» игре.
}

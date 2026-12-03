using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Этап 4. Хранит счёт и рисует его на UI.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private TMP_Text scorePlayer; // текст счёта игрока
    [SerializeField] private TMP_Text scoreAI;     // текст счёта ИИ
    [SerializeField] private int winScore = 11;    // до скольки играем (пригодится на этапе 5)

    public int PlayerScore { get; private set; }
    public int AIScore { get; private set; }

    /// <summary>Сообщает наружу, что счёт изменился (аргумент — кто забил).</summary>
    public event Action<int> OnScoreChanged;

    /// <summary>Этап 5: сообщает, что кто-то победил (аргумент — id победителя).</summary>
    public event Action<int> OnWin;

    // TODO(Этап 4): в OnEnable() подпишись: GoalZone.OnGoalScored += HandleGoal;
    // TODO(Этап 4): в OnDisable() отпишись: GoalZone.OnGoalScored -= HandleGoal;
    //   Правило: каждая подписка обязана иметь отписку, иначе утечка и ошибки при смене сцены.
    //
    // TODO(Этап 4): обработчик HandleGoal(int scorerId):
    //  - scorerId == 1 → PlayerScore++, иначе AIScore++;
    //  - обнови TMP-тексты: scorePlayer.text = PlayerScore.ToString();
    //  - вызови OnScoreChanged?.Invoke(scorerId).
    //
    // TODO(Этап 5): здесь же проверь победу:
    //  - PlayerScore >= winScore → OnWin?.Invoke(1); AIScore >= winScore → OnWin?.Invoke(2).
    //
    // TODO(Этап 5): метод ResetScore() — обнулить счёт и обновить UI (пригодится для рестарта без перезагрузки сцены).
}

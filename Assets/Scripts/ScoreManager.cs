using System;
using TMPro;
using UnityEngine;

/// <summary>
/// Этап 4 и 5 (решение). Счёт, UI и определение победителя.
/// </summary>
public class ScoreManager : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private TMP_Text scorePlayer;
    [SerializeField] private TMP_Text scoreAI;
    [SerializeField] private int winScore = 11;

    public int PlayerScore { get; private set; }
    public int AIScore { get; private set; }

    public event Action<int> OnScoreChanged;
    public event Action<int> OnWin;

    private void OnEnable()
    {
        GoalZone.OnGoalScored += HandleGoal;
    }

    private void OnDisable()
    {
        GoalZone.OnGoalScored -= HandleGoal;
    }

    private void HandleGoal(int scorerId)
    {
        if (scorerId == 1) PlayerScore++;
        else AIScore++;

        UpdateUI();
        OnScoreChanged?.Invoke(scorerId);

        if (PlayerScore >= winScore) OnWin?.Invoke(1);
        else if (AIScore >= winScore) OnWin?.Invoke(2);
    }

    private void UpdateUI()
    {
        if (scorePlayer != null) scorePlayer.text = PlayerScore.ToString();
        if (scoreAI != null) scoreAI.text = AIScore.ToString();
    }

    public void ResetScore()
    {
        PlayerScore = 0;
        AIScore = 0;
        UpdateUI();
    }
}

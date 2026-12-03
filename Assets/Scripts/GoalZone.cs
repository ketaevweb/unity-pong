using System;
using UnityEngine;

/// <summary>
/// Этап 4 (решение). Зона гола: сообщает о голе через статическое событие.
/// </summary>
public class GoalZone : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private int scorerId = 1; // 1 = игрок, 2 = ИИ

    public static event Action<int> OnGoalScored;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            OnGoalScored?.Invoke(scorerId);
        }
    }
}

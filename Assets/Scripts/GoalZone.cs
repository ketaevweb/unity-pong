using System;
using UnityEngine;

/// <summary>
/// Этап 4. Зона гола: невидимая стена-триггер за ракеткой.
/// Задача: сообщить всем, что мяч влетел в зону, и КТО при этом забил.
/// </summary>
public class GoalZone : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private int scorerId = 1; // кто забивает в эту зону: 1 = игрок, 2 = ИИ

    /// <summary>
    /// Событие «гол забит». В аргументе — id забившего (1 или 2).
    /// Подписывается ScoreManager (этап 4) и GameManager (этап 5).
    /// </summary>
    public static event Action<int> OnGoalScored;

    // TODO(Этап 4): реализуй OnTriggerEnter2D(Collider2D other):
    //  - проверь, что вошёл именно мяч: other.CompareTag("Ball");
    //  - если да — вызови событие: OnGoalScored?.Invoke(scorerId).
    //
    // Подсказки:
    //  - у коллайдера зоны в инспекторе должен быть включён Is Trigger;
    //  - событие static — одно на класс, поэтому две зоны шлют его в одно место;
    //  - «?.Invoke» нужен, потому что пока никто не подписан, событие равно null.
}

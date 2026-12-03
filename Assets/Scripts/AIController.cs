using UnityEngine;

/// <summary>
/// Этап 3. Простой ИИ-соперник: ракетка следит за мячом.
/// </summary>
public class AIController : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private Transform ball;        // перетащи Ball из Hierarchy в инспекторе
    [SerializeField] private float speed = 6f;      // максимальная скорость реакции
    [SerializeField] private float deadZone = 0.3f; // мёртвая зона, чтобы ракетка не дрожала
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;

    // TODO(Этап 3): в Update():
    //  - если ball == null, выйди из метода (return) — защита от ошибки;
    //  - цель по вертикали: ball.position.y;
    //  - если |цель - текущий Y| > deadZone — двигайся к цели,
    //    но не больше speed * Time.deltaTime за кадр (Mathf.MoveTowards);
    //  - ограничь Y через Mathf.Clamp, как у ракетки игрока.
    //
    // Вопрос на подумать (ответ пиши в DEVLOG.md):
    //  PaddleController и AIController почти одинаково двигают ракетку по Y.
    //  Как убрать дублирование? Общий компонент-«мотор»? Наследование?
    //  Что будет проще менять, когда захочешь заменить ИИ на второго игрока?
    private void Update()
    {
        // Твой код здесь
    }
}

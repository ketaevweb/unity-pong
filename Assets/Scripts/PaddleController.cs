using UnityEngine;

/// <summary>
/// Этап 1. Управление ракеткой игрока.
/// Задача: двигать ракетку по вертикали и не выпускать за границы поля.
/// </summary>
public class PaddleController : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float speed = 8f;   // скорость движения (юнитов в секунду)
    [SerializeField] private float minY = -4f;   // нижняя граница поля
    [SerializeField] private float maxY = 4f;    // верхняя граница поля

    // TODO(Этап 1): в Update() прочитай ввод: Input.GetAxisRaw("Vertical")
    // TODO(Этап 1): сдвинь transform.position по Y на input * speed * Time.deltaTime
    // TODO(Этап 1): ограничь Y через Mathf.Clamp(pos.y, minY, maxY)
    //
    // Подсказки:
    //  - Time.deltaTime — время прошлого кадра. Умножая скорость на него,
    //    движение перестаёт зависеть от FPS. Проверь: без него на 144 Гц мониторе
    //    ракетка будет летать почти вдвое быстрее, чем на 60 Гц.
    //  - input бывает -1, 0 или +1 (потому что GetAxisRaw, а не GetAxis).
    private void Update()
    {
        // Твой код здесь
    }
}

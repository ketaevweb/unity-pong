using UnityEngine;

/// <summary>
/// Этап 2. Запуск мяча и физика отскоков.
/// Задача: задать мячу скорость в случайном направлении, отскоки делают стены и Physics Material 2D.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BallLauncher : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float startSpeed = 6f;

    private Rigidbody2D rb;

    private void Awake()
    {
        // TODO(Этап 2): закэшируй компонент: rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        // TODO(Этап 2): запусти мяч — вызови Launch()
    }

    /// <summary>
    /// Запускает мяч из текущей позиции в случайном направлении.
    /// </summary>
    public void Launch()
    {
        // TODO(Этап 2): реализуй запуск:
        //  - случайный угол: Random.Range(-45f, 45f) относительно горизонтали;
        //  - случайная сторона: Random.value > 0.5f — вправо, иначе влево;
        //  - переведи угол в направление: new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)),
        //    угол в радианы: Mathf.Deg2Rad;
        //  - задай скорость: rb.velocity = dir * startSpeed.
    }

    /// <summary>
    /// Этап 5. Сброс мяча в центр поля и повторный запуск после гола.
    /// </summary>
    public void ResetAndLaunch()
    {
        // TODO(Этап 5): верни позицию в (0, 0), обнули velocity и вызови Launch().
        // Подсказка: rb.position = Vector2.zero; rb.velocity = Vector2.zero;
    }

    // TODO(Этап 6, по желанию): добавь OnCollisionEnter2D и проиграй звук отскока.
}

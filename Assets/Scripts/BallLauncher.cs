using UnityEngine;

/// <summary>
/// Этап 2 и 5 (решение). Запуск мяча, сброс и повторная подача.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class BallLauncher : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float startSpeed = 6f;
    [SerializeField] private float maxLaunchAngle = 45f;

    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        Launch();
    }

    /// <summary>
    /// Запускает мяч в случайном направлении: ±maxLaunchAngle к горизонтали,
    /// случайно вправо или влево.
    /// </summary>
    public void Launch()
    {
        float angleDeg = Random.Range(-maxLaunchAngle, maxLaunchAngle);
        float rad = angleDeg * Mathf.Deg2Rad;

        Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
        if (Random.value > 0.5f) dir.x = -dir.x; // случайная сторона поля

        rb.velocity = dir * startSpeed;
    }

    /// <summary>
    /// Возвращает мяч в центр поля и запускает заново.
    /// </summary>
    public void ResetAndLaunch()
    {
        rb.position = Vector2.zero;
        rb.velocity = Vector2.zero;
        Launch();
    }

    /// <summary>
    /// Останавливает мяч (для экрана Game Over).
    /// </summary>
    public void Stop()
    {
        rb.velocity = Vector2.zero;
    }
}

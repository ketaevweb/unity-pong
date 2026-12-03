using UnityEngine;

/// <summary>
/// Этап 3 (решение). Простой ИИ: следует за Y мяча с ограниченной скоростью.
/// </summary>
public class AIController : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private Transform ball;
    [SerializeField] private float speed = 6f;
    [SerializeField] private float deadZone = 0.3f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;

    private void Update()
    {
        if (ball == null) return;

        float targetY = ball.position.y;
        float currentY = transform.position.y;

        if (Mathf.Abs(targetY - currentY) > deadZone)
        {
            float newY = Mathf.MoveTowards(currentY, targetY, speed * Time.deltaTime);
            Vector3 pos = transform.position;
            pos.y = Mathf.Clamp(newY, minY, maxY);
            transform.position = pos;
        }
    }
}

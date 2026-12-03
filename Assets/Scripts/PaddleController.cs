using UnityEngine;

/// <summary>
/// Этап 1 (решение). Управление ракеткой игрока.
/// </summary>
public class PaddleController : MonoBehaviour
{
    [Header("Настройки")]
    [SerializeField] private float speed = 8f;
    [SerializeField] private float minY = -4f;
    [SerializeField] private float maxY = 4f;

    private void Update()
    {
        float input = Input.GetAxisRaw("Vertical");

        Vector3 pos = transform.position;
        pos.y = Mathf.Clamp(pos.y + input * speed * Time.deltaTime, minY, maxY);
        transform.position = pos;
    }
}

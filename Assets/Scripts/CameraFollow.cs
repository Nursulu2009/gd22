using UnityEngine;

public class CameraFollowAdvanced : MonoBehaviour
{
    public Transform player; // Игрок
    public Vector3 offset = new Vector3(0, 5, -10); // Смещение камеры
    public float smoothSpeed = 0.1f; // Плавность следования

    // Параметры тряски
    private float shakeDuration = 0f;
    private float shakeMagnitude = 0.3f;

    private Vector3 initialPosition;

    void Start()
    {
        // Если игрок не назначен в инспекторе, пробуем найти по тегу
        if (player == null)
        {
            GameObject obj = GameObject.FindWithTag("Player");
            if (obj != null)
                player = obj.transform;
        }

        initialPosition = transform.localPosition;
    }

    void LateUpdate()
    {
        if (player == null) return;

        // 1️⃣ Следование за игроком с плавностью
        Vector3 desiredPosition = player.position + offset;
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // 2️⃣ Плавная тряска камеры
        if (shakeDuration > 0)
        {
            Vector3 shakeOffset = Random.insideUnitSphere * shakeMagnitude;
            transform.position += shakeOffset;
            shakeDuration -= Time.deltaTime;
        }

        // 3️⃣ Лёгкая покачивающая анимация при движении игрока
        float sway = Mathf.Sin(Time.time * 2f) * 0.05f; // небольшое колебание
        transform.position += new Vector3(sway, 0, 0);
    }

    // Вызов для тряски камеры (например, при попадании врага)
    public void ShakeCamera(float duration, float magnitude = 0.3f)
    {
        shakeDuration = duration;
        shakeMagnitude = magnitude;
    }
}

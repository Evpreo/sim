using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Вращает воздушный винт: тем быстрее, чем больше сглаженный газ двигателя.
    /// На большой газ лопасти заменяются полупрозрачным диском — так выглядит крутящийся винт.
    /// </summary>
    public sealed class PlanePropeller : MonoBehaviour
    {
        [SerializeField] private PlaneEngine _engine;

        [Tooltip("Угловая скорость винта на холостом ходу, рад/с.")]
        [SerializeField, Min(0f)] private float _idleSpeed = 6f;

        [Tooltip("Угловая скорость винта при полном газе, рад/с.")]
        [SerializeField, Min(0f)] private float _maxSpeed = 60f;

        [Tooltip("Полупрозрачный диск вместо лопастей при большом газе (необязательно).")]
        [SerializeField] private GameObject _blurDisc;

        private void Update()
        {
            if (_engine == null) return;
            float throttle = _engine.SmoothedThrottle;

            // Винт вращается вокруг своей оси — это локальная ось Z объекта (она смотрит вперёд, как у самолёта).
            transform.Rotate(0f, 0f, Mathf.Lerp(_idleSpeed, _maxSpeed, throttle) * Time.deltaTime, Space.Self);

            if (_blurDisc != null) _blurDisc.SetActive(throttle > 0.3f);
        }
    }
}

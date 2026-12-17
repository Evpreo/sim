using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Быстрый перезапуск без выхода из Play Mode:
    ///   R — вернуть самолёт на старт полосы (газ и рули обнуляются);
    ///   F — воздушный старт: высота 300 м, скорость 45 м/с (проверка устойчивости из задания).
    /// </summary>
    public sealed class PlaneReset : MonoBehaviour
    {
        [SerializeField] private Rigidbody _body;
        [SerializeField] private PlaneController _controller;
        [SerializeField] private PlaneEngine _engine;
        [Tooltip("Необязательно: трасса из колец — её счёт тоже обнуляется.")]
        [SerializeField] private GateCourse _course;

        [Tooltip("Начальное положение воздушного старта, м.")]
        [SerializeField] private Vector3 _airStartPosition = new Vector3(0f, 300f, 0f);

        [Tooltip("Скорость воздушного старта, м/с.")]
        [SerializeField, Min(0f)] private float _airStartSpeed = 45f;

        private Vector3 _runwayPosition;
        private Quaternion _runwayRotation;

        private void Awake()
        {
            // Где самолёт стоит в сцене — это и есть старт полосы.
            _runwayPosition = _body.position;
            _runwayRotation = _body.rotation;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null) return;

            if (keyboard.rKey.wasPressedThisFrame) Place(_runwayPosition, _runwayRotation, 0f);
            if (keyboard.fKey.wasPressedThisFrame) Place(_airStartPosition, _runwayRotation, _airStartSpeed);
        }

        /// <summary>Ставит самолёт в заданную точку с заданной скоростью и обнуляет управление.</summary>
        private void Place(Vector3 position, Quaternion rotation, float speed)
        {
            _controller.ResetControls();
            _engine.ResetThrottle();

            // Перемещаем само физическое тело. У самолёта включена интерполяция, и если двигать
            // transform, интерполяция на следующем кадре вернёт его к старой позе тела.
            _body.position = position;
            _body.rotation = rotation;
            _body.linearVelocity = rotation * Vector3.forward * speed;
            _body.angularVelocity = Vector3.zero;

            if (_course != null) _course.ResetCourse();
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Клавиша R возвращает дрон на старт и обнуляет трассу:
    /// пролёт можно повторить, не перезапуская Play Mode.
    /// </summary>
    public sealed class FlightReset : MonoBehaviour
    {
        [SerializeField] private Rigidbody _drone;
        [SerializeField] private GateCourse _course;

        private Vector3 _startPosition;
        private Quaternion _startRotation;

        private void Awake()
        {
            // Запоминаем, где дрон стоит в сцене, — это и есть старт.
            _startPosition = _drone.position;
            _startRotation = _drone.rotation;
        }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
                Restart();
        }

        public void Restart()
        {
            _drone.position = _startPosition;
            _drone.rotation = _startRotation;
            _drone.linearVelocity = Vector3.zero;
            _drone.angularVelocity = Vector3.zero;

            if (_course != null)
                _course.ResetCourse();
        }
    }
}

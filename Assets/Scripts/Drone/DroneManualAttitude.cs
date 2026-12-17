using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Ручное управление ориентацией: клавиши задают угловые ускорения вокруг трёх осей корпуса.
    ///   W / S — тангаж:   нос вниз / вверх       → дрон уходит вперёд / назад;
    ///   A / D — крен:     наклон влево / вправо  → дрон уходит влево / вправо;
    ///   Q / E — рыскание: поворот влево / вправо вокруг вертикали.
    /// Сам по себе этот компонент ничего не выравнивает: отпустили клавишу — наклон остаётся.
    /// Возвращает корпус к горизонту DroneAutoLevel.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneManualAttitude : MonoBehaviour
    {
        [Tooltip("Угловое ускорение тангажа (W/S), рад/с².")]
        [SerializeField, Min(0f)] private float pitchAcceleration = 4f;

        [Tooltip("Угловое ускорение крена (A/D), рад/с².")]
        [SerializeField, Min(0f)] private float rollAcceleration = 4f;

        [Tooltip("Угловое ускорение рыскания (Q/E), рад/с².")]
        [SerializeField, Min(0f)] private float yawAcceleration = 2f;

        private Rigidbody _body;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            // Ввод по каждой оси: -1, 0 или +1.
            float pitch = (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f);
            float roll = (keyboard.aKey.isPressed ? 1f : 0f) - (keyboard.dKey.isPressed ? 1f : 0f);
            float yaw = (keyboard.eKey.isPressed ? 1f : 0f) - (keyboard.qKey.isPressed ? 1f : 0f);

            // Момент вокруг ЛОКАЛЬНЫХ осей корпуса. Знаки подобраны по правилу левой руки
            // (большой палец левой руки — вдоль положительной оси, согнутые пальцы — положительный поворот):
            //   +X — ось up корпуса заваливается к носу, дрон летит вперёд (W);
            //   +Z — ось up заваливается влево, дрон летит влево (A);
            //   +Y — нос уходит вправо (E).
            Vector3 torque = new Vector3(
                pitch * pitchAcceleration,
                yaw * yawAcceleration,
                roll * rollAcceleration);

            _body.AddRelativeTorque(torque, ForceMode.Acceleration);
        }
    }
}

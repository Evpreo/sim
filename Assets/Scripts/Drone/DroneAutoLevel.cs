using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Стабилизатор: возвращает корпус дрона к горизонту, но не мешает ручному рысканию (Q/E).
    /// Момент складывается из двух частей (ПД-регулятор):
    ///   «пружина»    — пропорциональна ошибке ориентации: насколько up дрона отклонён от вертикали;
    ///   «амортизатор» — направлен против угловой скорости наклона, чтобы корпус не проскочил горизонт
    ///                   и не раскачивался (пружина без амортизатора — маятник, который вечно колеблется).
    /// Клавиша T включает и выключает стабилизацию: так удобно сравнить полёт с ней и без неё.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneAutoLevel : MonoBehaviour
    {
        [Tooltip("returnGain (k_p): насколько сильно момент-пружина тянет корпус к горизонту.")]
        [SerializeField, Min(0f)] private float returnGain = 8f;

        [Tooltip("dampingGain (k_d): насколько сильно момент-амортизатор гасит вращение наклона.")]
        [SerializeField, Min(0f)] private float dampingGain = 3f;

        [Tooltip("Клавиша включения и выключения стабилизации.")]
        [SerializeField] private Key toggleKey = Key.T;

        private Rigidbody _body;

        /// <summary>Работает ли стабилизация прямо сейчас. Выводится на HUD.</summary>
        public bool IsStabilizing { get; set; } = true;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void Update()
        {
            // Нажатие ловим в Update: wasPressedThisFrame истинно ровно один кадр.
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard[toggleKey].wasPressedThisFrame)
                IsStabilizing = !IsStabilizing;
        }

        private void FixedUpdate()
        {
            // Режим без стабилизации: ничего не делаем, дрон ведёт себя как ручной.
            if (!IsStabilizing)
                return;

            // Дрон перевернулся сильнее чем на 90°: ось возврата не определена — стабилизатор молчит.
            if (Vector3.Dot(transform.up, Vector3.up) <= 0f)
                return;

            // 1. Ошибка ориентации: кратчайший поворот от текущего up корпуса к мировой вертикали.
            Quaternion error = Quaternion.FromToRotation(transform.up, Vector3.up);
            error = Quaternion.Normalize(error);
            error.ToAngleAxis(out float angleDegrees, out Vector3 axis);
            if (angleDegrees > 180f) angleDegrees -= 360f;

            float angleRadians = angleDegrees * Mathf.Deg2Rad;

            // 2. Угловая скорость только наклона: вращение вокруг собственного up — это рыскание,
            //    его оставляем пилоту.
            Vector3 tiltVelocity = Vector3.ProjectOnPlane(
                _body.angularVelocity, transform.up);

            // 3. Пружина + амортизатор. Ось и скорость заданы в мировых координатах,
            //    поэтому момент тоже мировой (AddTorque, а не AddRelativeTorque).
            Vector3 correction = axis * (angleRadians * returnGain)
                - tiltVelocity * dampingGain;

            _body.AddTorque(correction, ForceMode.Acceleration);
        }
    }
}

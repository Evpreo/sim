using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Пропеллерный двигатель: тяга вдоль forward, плавный отклик на газ, спад тяги со скоростью.
    /// </summary>
    public sealed class PlaneEngine : MonoBehaviour
    {
        [SerializeField] private Rigidbody _body;

        [Tooltip("Тяга на месте при полном газе, Н.")]
        [SerializeField, Min(0f)] private float _maxThrust = 3500f;

        [Tooltip("Скорость, м/с, на которой тяга исчезает: лопасти уже «не зацепляют» воздух.")]
        [SerializeField, Min(1f)] private float _zeroThrustSpeed = 80f;

        [Tooltip("Скорость отклика газа, 1/с: от 0 до 100 % газа за 1/response секунд.")]
        [SerializeField, Min(0f)] private float _response = 2f;

        private float _smoothedThrottle;

        /// <summary>Заданный газ 0..1 (положение рычага газа). Задаёт PlaneController.</summary>
        public float Throttle { get; set; }

        /// <summary>Текущая тяга, Н.</summary>
        public float Thrust { get; private set; }

        /// <summary>Сглаженный газ 0..1 — то, что двигатель уже «переварил».</summary>
        public float SmoothedThrottle => _smoothedThrottle;

        private void FixedUpdate()
        {
            // Тяга меняется не мгновенно: сначала сглаживается газ и лишь потом подставляется в формулу.
            // MoveTowards двигает значение к цели с постоянной скоростью response (доля полного газа в секунду).
            _smoothedThrottle = Mathf.MoveTowards(_smoothedThrottle, Mathf.Clamp01(Throttle), _response * Time.fixedDeltaTime);

            // Скорость именно ВДОЛЬ НОСА. Не меньше нуля: иначе при откате назад тяга «вырастет».
            float forwardSpeed = Mathf.Max(0f, Vector3.Dot(_body.linearVelocity, transform.forward));

            // Т = Tmax · газ · (1 − v / v0): с ростом скорости тяга падает и на v0 обнуляется.
            Thrust = _maxThrust * _smoothedThrottle * Mathf.Clamp01(1f - forwardSpeed / _zeroThrustSpeed);

            // Сила приложена там, где стоит двигатель (в носу), и смотрит вдоль носа самолёта.
            _body.AddForceAtPosition(transform.forward * Thrust, transform.position, ForceMode.Force);
        }

        /// <summary>Сброс двигателя после возврата самолёта на старт: газ и тяга обнуляются.</summary>
        public void ResetThrottle()
        {
            Throttle = 0f;
            _smoothedThrottle = 0f;
            Thrust = 0f;
        }
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Тяга дрона. Сила приложена вдоль оси up корпуса, а не вдоль мировой вертикали:
    /// наклонили дрон — тяга наклонилась вместе с ним, и появилась горизонтальная составляющая.
    /// Газ: Space — прибавить тягу (набор высоты), LeftShift — убрать часть тяги (снижение).
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public sealed class DroneLift : MonoBehaviour
    {
        [Tooltip("Тяга при отпущенном газе, м/с². Если равна g (9,81), ровный дрон висит на месте.")]
        [SerializeField, Min(0f)] private float hoverAcceleration = 9.81f;

        [Tooltip("Во сколько раз тяга больше (Space) или меньше (LeftShift) при полностью зажатом газе.")]
        [SerializeField, Min(1f)] private float throttleScale = 1.4f;

        [Tooltip("Как быстро газ доходит до нажатого значения (доля от полного газа в секунду).")]
        [SerializeField, Min(0.1f)] private float throttleSpeed = 3f;

        private Rigidbody _body;
        private float _throttle; // текущий газ: плавно движется к тому, что просит пилот

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            // 1. Что просит пилот: -1 (Shift), 0 (ничего) или +1 (Space).
            float targetThrottle = 0f;
            Keyboard keyboard = Keyboard.current;
            if (keyboard != null)
            {
                if (keyboard.spaceKey.isPressed) targetThrottle += 1f;
                if (keyboard.leftShiftKey.isPressed) targetThrottle -= 1f;
            }

            // 2. Винты разгоняются не мгновенно, поэтому газ плавно движется к запросу пилота.
            _throttle = Mathf.MoveTowards(_throttle, targetThrottle, throttleSpeed * Time.deltaTime);

            // 3. Переводим газ в величину тяги: 0 — висение, +1 — тяга в throttleScale раз больше,
            //    -1 — во столько же раз меньше.
            float power = _throttle < 0f
                ? Mathf.Lerp(1f, 1f / throttleScale, -_throttle)
                : Mathf.Lerp(1f, throttleScale, _throttle);

            // 4. Сила направлена вдоль оси up КОРПУСА. ForceMode.Acceleration задаёт силу сразу
            //    как ускорение, поэтому она не зависит от массы дрона.
            _body.AddForce(transform.up * (hoverAcceleration * power), ForceMode.Acceleration);
        }
    }
}

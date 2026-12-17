using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Аэродинамическая поверхность: крыло, стабилизатор или киль. Сила считается по скорости
    /// <b>самой точки</b> поверхности (с учётом вращения корпуса) и прикладывается в этой точке.
    /// Оси поверхности: forward — хорда, right — размах, up — нормаль профиля.
    /// </summary>
    public sealed class AeroSurface : MonoBehaviour
    {
        [SerializeField] private Rigidbody _body;

        [Header("Геометрия")]
        [Tooltip("Площадь поверхности S, м².")]
        [SerializeField, Min(0f)] private float _area = 8f;

        [Header("Профиль")]
        [Tooltip("Наклон кривой подъёмной силы dCL/dα, 1/рад: насколько прибавляется CL на 1 радиан угла атаки.")]
        [SerializeField] private float _liftSlope = 5f;
        [Tooltip("Угол нулевой подъёмной силы, °: при таком угле атаки подъёмной силы нет.")]
        [SerializeField] private float _zeroLiftAoa = -3f;
        [Tooltip("Угол срыва, ° (считается от угла нулевой подъёмной силы): за ним подъёмная сила падает.")]
        [SerializeField] private float _stallAoa = 15f;
        [Tooltip("CD0 — сопротивление при нулевой подъёмной силе.")]
        [SerializeField] private float _cd0 = 0.03f;
        [Tooltip("Индуктивное сопротивление: вклад CL².")]
        [SerializeField] private float _inducedFactor = 0.06f;

        [Header("Рули")]
        [Tooltip("На сколько градусов эквивалентно меняется угол атаки при отклонении руля на 1.")]
        [SerializeField, Min(0f)] private float _controlAuthority;

        private float _deflection;

        /// <summary>Отклонение руля: −1..+1. Положительное отклонение увеличивает подъёмную силу поверхности.</summary>
        public float Deflection
        {
            get => _deflection;
            set => _deflection = Mathf.Clamp(value, -1f, 1f);
        }

        /// <summary>Глубина срыва этой поверхности за последний шаг физики: 0 — срыва нет, 1 — полный срыв.</summary>
        public float StallDepth { get; private set; }

        /// <summary>Подъёмная сила за последний шаг физики, Н (для телеметрии и проверок).</summary>
        public float Lift { get; private set; }

        /// <summary>Сопротивление за последний шаг физики, Н (для телеметрии и проверок).</summary>
        public float Drag { get; private set; }

        private void FixedUpdate()
        {
            Vector3 position = transform.position;

            // Скорость именно ЭТОЙ точки, а не центра масс: когда корпус вращается,
            // хвост движется иначе, чем нос. Именно на этом держится устойчивость и демпфирование.
            Vector3 velocity = _body.GetPointVelocity(position);
            float speed = velocity.magnitude;
            if (speed < 0.5f)
            {
                // Стоим на месте: направление потока не определено, силы нет.
                StallDepth = 0f;
                Lift = 0f;
                Drag = 0f;
                return;
            }

            // flowDir — направление скорости точки. Подъёмная сила перпендикулярна и потоку, и размаху,
            // поэтому её направление — векторное произведение потока и оси right.
            Vector3 flowDir = velocity / speed;
            Vector3 liftAxis = Vector3.Cross(flowDir, transform.right);
            if (liftAxis.sqrMagnitude < 1e-6f) return;   // поток идёт вдоль размаха — подъёмной силы нет
            liftAxis.Normalize();

            // Угол атаки в локальных осях поверхности. Руль ничего не «толкает» напрямую —
            // он лишь меняет эффективный угол атаки, а дальше работает та же формула подъёмной силы.
            float aoa = AeroMath.AngleOfAttack(transform.InverseTransformDirection(velocity));
            float alpha = aoa + _deflection * _controlAuthority * Mathf.Deg2Rad - _zeroLiftAoa * Mathf.Deg2Rad;

            float cl = AeroMath.LiftCoefficient(alpha, _liftSlope, _stallAoa * Mathf.Deg2Rad, out float stallDepth);
            float cd = AeroMath.DragCoefficient(_cd0, _inducedFactor, cl, alpha, stallDepth);
            StallDepth = stallDepth;

            // q·S — общий множитель обеих сил; C_L и C_D переводят его в ньютоны.
            float qS = AeroMath.DynamicPressure(speed) * _area;
            Lift = qS * cl;
            Drag = qS * cd;

            // Подъёмная сила — поперёк потока, сопротивление — против потока. Обе — в точке поверхности.
            Vector3 force = liftAxis * Lift - flowDir * Drag;
            _body.AddForceAtPosition(force, position, ForceMode.Force);
        }
    }
}

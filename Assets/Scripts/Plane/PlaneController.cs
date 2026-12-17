using UnityEngine;
using UnityEngine.InputSystem;

namespace SimulationCourse
{
    /// <summary>
    /// Читает Action Map «Plane» и раздаёт сигналы модулям: Pitch → руль высоты, Roll → элероны,
    /// Yaw → руль направления, Throttle → двигатель. Управление аэродинамическое: отклоняем руль,
    /// а не прикладываем момент. Здесь же задаются центр масс и моменты инерции самолёта.
    /// </summary>
    public sealed class PlaneController : MonoBehaviour
    {
        [Header("Ввод (действия из PlaneControls)")]
        [SerializeField] private InputActionReference _pitch;
        [SerializeField] private InputActionReference _roll;
        [SerializeField] private InputActionReference _yaw;
        [SerializeField] private InputActionReference _throttle;

        [Header("Корпус")]
        [SerializeField] private Rigidbody _body;
        [Tooltip("Центр масс в локальных координатах самолёта: между крыльями, чуть ближе к носу, чем хвост.")]
        [SerializeField] private Vector3 _centerOfMass = Vector3.zero;
        [Tooltip("Моменты инерции (тангаж X, рысканье Y, крен Z), кг·м².")]
        [SerializeField] private Vector3 _inertiaTensor = new Vector3(2000f, 2500f, 1500f);

        [Header("Модули")]
        [SerializeField] private AeroSurface _leftWing;
        [SerializeField] private AeroSurface _rightWing;
        [SerializeField] private AeroSurface _elevator;
        [SerializeField] private AeroSurface _rudder;
        [SerializeField] private PlaneEngine _engine;

        [Tooltip("Скорость перемещения рычага газа: доля полного газа в секунду.")]
        [SerializeField, Min(0f)] private float _throttleRate = 0.5f;

        // Положение рычага газа 0..1: газ остаётся там, где его оставили.
        private float _throttleLevel;

        /// <summary>Текущий газ 0..1 (положение рычага). Читает HUD.</summary>
        public float ThrottleLevel => _throttleLevel;

        private void Awake()
        {
            // Центр масс и тензор инерции Unity считает по коллайдерам, а нам нужны известные значения.
            // В инспекторе они не сериализуются, поэтому задаём в коде и до первого шага физики.
            _body.centerOfMass = _centerOfMass;
            _body.inertiaTensor = _inertiaTensor;
            _body.inertiaTensorRotation = Quaternion.identity;
        }

        private void OnEnable()
        {
            // Действия в ассете сами не включаются — включаем и выключаем их вместе с компонентом.
            _pitch.action.Enable();
            _roll.action.Enable();
            _yaw.action.Enable();
            _throttle.action.Enable();
        }

        private void OnDisable()
        {
            _pitch.action.Disable();
            _roll.action.Disable();
            _yaw.action.Disable();
            _throttle.action.Disable();
        }

        private void FixedUpdate()
        {
            // Читаем ввод в FixedUpdate: рули и газ должны меняться с тем же шагом, что и силы.
            float pitch = _pitch.action.ReadValue<float>();   // +1 — штурвал на себя, нос вверх
            float roll = _roll.action.ReadValue<float>();     // +1 — крен вправо
            float yaw = _yaw.action.ReadValue<float>();       // +1 — нос вправо

            // Положительное отклонение поверхности увеличивает её подъёмную силу.
            _elevator.Deflection = -pitch;                    // подъёмная сила хвоста вниз → нос вверх
            _leftWing.Deflection = roll;                      // левое крыло несёт больше → крен вправо
            _rightWing.Deflection = -roll;
            _rudder.Deflection = yaw;                         // боковая сила киля влево → нос вправо

            // Газ — «рычаг», а не «педаль»: накапливаем положение, а не берём мгновенное значение.
            // Зажали Shift на 2 секунды — газ 100 %; отпустили — газ остался. Ctrl убавляет.
            _throttleLevel = Mathf.Clamp01(_throttleLevel + _throttle.action.ReadValue<float>() * _throttleRate * Time.fixedDeltaTime);
            _engine.Throttle = _throttleLevel;
        }

        /// <summary>Сброс управления после возврата самолёта на старт: газ на ноль, рули нейтральны.</summary>
        public void ResetControls()
        {
            _throttleLevel = 0f;
            _engine.Throttle = 0f;
            _elevator.Deflection = 0f;
            _leftWing.Deflection = 0f;
            _rightWing.Deflection = 0f;
            _rudder.Deflection = 0f;
        }
    }
}

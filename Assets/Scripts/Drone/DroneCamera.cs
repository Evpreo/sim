using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Камера, которая летит за дроном: держится позади него по курсу и смотрит вперёд по курсу.
    /// Курс — это только рыскание (куда повёрнут нос в горизонтальной плоскости). Тангаж и крен
    /// корпуса в курс не входят, поэтому когда дрон наклоняется, горизонт в кадре не заваливается,
    /// а когда он разворачивается клавишами Q/E — камера поворачивается вместе с ним.
    /// </summary>
    public sealed class DroneCamera : MonoBehaviour
    {
        [Tooltip("За кем лететь (дрон).")]
        [SerializeField] private Transform _target;

        [Tooltip("Где камера стоит относительно курса дрона, м: выше (+Y) и позади (−Z).")]
        [SerializeField] private Vector3 _offset = new Vector3(0f, 1.8f, -5.5f);

        [Tooltip("Насколько точка, на которую смотрит камера, вынесена вперёд по курсу дрона, м: так в кадре видно следующую рамку.")]
        [SerializeField] private float _lookAhead = 2.5f;

        [Tooltip("Как быстро камера догоняет нужное положение и поворот.")]
        [SerializeField, Min(0f)] private float _followSpeed = 5f;

        private void LateUpdate()
        {
            if (_target == null)
                return;

            // 1. Курс дрона: направление носа, спроецированное на горизонтальную плоскость.
            Vector3 heading = _target.forward;
            heading.y = 0f;
            if (heading.sqrMagnitude < 0.0001f)
                return; // нос смотрит строго вверх или вниз — курс не определён, камера ждёт

            Quaternion course = Quaternion.LookRotation(heading.normalized);

            // 2. Где камера должна стоять и что должно быть в центре кадра.
            Vector3 desiredPosition = _target.position + course * _offset;
            Vector3 lookTarget = _target.position + course * (Vector3.forward * _lookAhead);
            Quaternion desiredRotation = Quaternion.LookRotation(lookTarget - desiredPosition);

            // 3. Плавное движение: за любой отрезок времени камера проходит одну и ту же долю
            //    оставшегося пути, поэтому быстро догоняет вблизи и не летит рывком вдогонку.
            float step = 1f - Mathf.Exp(-_followSpeed * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desiredPosition, step);
            transform.rotation = Quaternion.Slerp(transform.rotation, desiredRotation, step);
        }
    }
}

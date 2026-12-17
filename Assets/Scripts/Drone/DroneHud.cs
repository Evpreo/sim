using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Экранная панель (HUD): счётчик рамок, таймер трассы, состояние стабилизатора
    /// и подсказка по клавишам. Рисуется через OnGUI, без Canvas.
    /// </summary>
    public sealed class DroneHud : MonoBehaviour
    {
        [SerializeField] private GateCourse _course;
        [SerializeField] private Rigidbody _drone;
        [SerializeField] private DroneAutoLevel _autoLevel;
        [SerializeField] private int _fontSize = 18;

        private GUIStyle _style;

        private void OnGUI()
        {
            // Стиль создаём один раз: по нему же считаем размер панели.
            if (_style == null)
                _style = new GUIStyle(GUI.skin.label) { fontSize = _fontSize, richText = true };

            string text = BuildText();
            Vector2 size = _style.CalcSize(new GUIContent(text));
            GUI.Box(new Rect(10f, 10f, size.x + 20f, size.y + 12f), GUIContent.none);
            GUI.Label(new Rect(20f, 16f, size.x, size.y), text, _style);
        }

        private string BuildText()
        {
            if (_course == null || _drone == null)
                return "HUD: назначьте в инспекторе GateCourse и Rigidbody дрона";

            // Трасса: сколько рамок пройдено, сколько из них без касаний и сколько задето.
            string text = $"Рамки: <b>{_course.Passed}/{_course.Total}</b>   Без касаний: <b>{_course.CleanPassed}</b>   Задето: <b>{_course.TouchedCount}</b>\n";
            text += $"Время: <b>{_course.Elapsed:F2} с</b>";

            if (_course.Finished)
            {
                text += _course.CleanFinished
                    ? "   <b>Финиш — чистый пролёт!</b>"
                    : "   <b>Финиш — есть задетые рамки</b>";
            }

            // Полёт: стабилизатор, наклон корпуса, высота.
            float tilt = Vector3.Angle(_drone.transform.up, Vector3.up);
            string stabilization = _autoLevel != null && _autoLevel.IsStabilizing ? "ВКЛ" : "ВЫКЛ";
            text += $"\nСтабилизация: <b>{stabilization}</b>   Наклон: {tilt:F0}°   Высота: {_drone.position.y:F1} м";

            // Подсказка по управлению.
            text += "\nW/S — вперёд/назад   A/D — влево/вправо   Q/E — разворот";
            text += "\nSpace/Shift — газ   T — стабилизация   R — заново";

            return text;
        }
    }
}

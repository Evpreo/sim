using UnityEngine;

namespace SimulationCourse
{
    /// <summary>
    /// Формулы аэродинамики, общие для крыла, стабилизатора и киля:
    /// скоростной напор, угол атаки, коэффициенты подъёмной силы и сопротивления.
    /// </summary>
    public static class AeroMath
    {
        /// <summary>Плотность воздуха у земли, кг/м³.</summary>
        public const float AirDensity = 1.225f;

        /// <summary>
        /// Какая доля подъёмной силы теряется при полном срыве (от максимума).
        /// Сразу за критическим углом поток отрывается от верхней поверхности,
        /// и крыло теряет больше половины подъёмной силы.
        /// </summary>
        private const float StallLiftDrop = 0.55f;

        /// <summary>
        /// Сопротивление сорвавшейся поверхности: она тормозит, как плоская пластина
        /// поперёк потока. Это множитель при |sin α| для полного срыва.
        /// </summary>
        private const float StallDrag = 2f;

        /// <summary>Скоростной напор q = ½·ρ·V², Па. На него умножаются площадь и коэффициенты, чтобы получить силу в ньютонах.</summary>
        public static float DynamicPressure(float speed)
        {
            return 0.5f * AirDensity * speed * speed;
        }

        /// <summary>
        /// Угол атаки (в радианах) между хордой поверхности (её ось Z) и набегающим потоком.
        /// Скорость передаётся в локальных осях поверхности. Поток приходит снизу — угол положительный.
        /// </summary>
        public static float AngleOfAttack(Vector3 localVelocity)
        {
            // Точка движется вперёд и чуть вниз (v.y < 0) — значит, набегающий воздух идёт снизу,
            // то есть поверхность «открыта» ему навстречу: угол атаки положительный.
            return Mathf.Atan2(-localVelocity.y, localVelocity.z);
        }

        /// <summary>
        /// Коэффициент подъёмной силы C_L(α). До угла срыва растёт линейно: C_L = k·α.
        /// За углом срыва поток срывается, и C_L падает; stallDepth (0..1) показывает глубину срыва.
        /// </summary>
        /// <param name="alpha">Угол атаки от угла нулевой подъёмной силы, рад.</param>
        /// <param name="liftSlope">Наклон кривой dC_L/dα, 1/рад.</param>
        /// <param name="stallAoa">Угол срыва, рад (тоже отсчитывается от нулевой подъёмной силы).</param>
        /// <param name="stallDepth">Глубина срыва: 0 — срыва нет, 1 — полный срыв.</param>
        public static float LiftCoefficient(float alpha, float liftSlope, float stallAoa, out float stallDepth)
        {
            if (stallAoa <= 0f)
            {
                // Угол срыва задан нулём — срыв отключён, работает только линейная часть.
                stallDepth = 0f;
                return liftSlope * alpha;
            }

            // Глубина срыва: 0 на критическом угле и 1, когда угол вдвое больше критического.
            // Срыв симметричен: на отрицательных углах всё то же самое, только с другим знаком.
            stallDepth = Mathf.Clamp01((Mathf.Abs(alpha) - stallAoa) / stallAoa);
            if (stallDepth <= 0f)
                return liftSlope * alpha;

            // За критическим углом от максимума C_L отнимаем долю, которая растёт с глубиной срыва.
            float clMax = liftSlope * stallAoa;
            float drop = StallLiftDrop * StallShape(stallDepth);
            return Mathf.Sign(alpha) * clMax * (1f - drop);
        }

        /// <summary>
        /// Коэффициент сопротивления C_D: профильное (обтекание поверхности) + индуктивное
        /// (побочный эффект подъёмной силы) + «пластина поперёк потока» при срыве.
        /// </summary>
        /// <param name="cd0">C_D0 — сопротивление при нулевой подъёмной силе.</param>
        /// <param name="inducedFactor">Индуктивный множитель: вклад C_L².</param>
        /// <param name="cl">Текущий коэффициент подъёмной силы.</param>
        /// <param name="alpha">Угол атаки от нулевой подъёмной силы, рад (нужен для срывной добавки).</param>
        /// <param name="stallDepth">Глубина срыва из LiftCoefficient.</param>
        public static float DragCoefficient(float cd0, float inducedFactor, float cl, float alpha, float stallDepth)
        {
            float cd = cd0 + inducedFactor * cl * cl;

            // Сорвавшаяся поверхность тормозит как щиток: добавка растёт и с углом (sin α), и с глубиной срыва.
            if (stallDepth > 0f)
                cd += StallDrag * Mathf.Abs(Mathf.Sin(alpha)) * StallShape(stallDepth);

            return cd;
        }

        /// <summary>
        /// Форма срыва по глубине (0..1): s·(2 − s). Провал C_L получается резким сразу за критическим
        /// углом, а дальше меняется медленно — так ведёт себя настоящее крыло.
        /// </summary>
        private static float StallShape(float depth)
        {
            return depth * (2f - depth);
        }
    }
}

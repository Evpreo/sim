using UnityEngine;

/// <summary>Counts shots and hits and shows a short on-screen summary.</summary>
public class ScoreBoard : MonoBehaviour
{
    [SerializeField] CannonController cannon;
    [SerializeField] int fontSize = 18;

    [Header("Stats")]
    [SerializeField] int shots;
    [SerializeField] int hits;

    GUIStyle style;

    public int Shots => shots;
    public int Hits => hits;

    public void RegisterShot()
    {
        shots++;
    }

    public void RegisterHit(Target target)
    {
        hits++;
        Debug.Log($"Hit: target m = {target.Mass:F2} kg, r = {target.Radius:F2} m. Hits {hits}/{shots}");
    }

    void OnGUI()
    {
        style ??= new GUIStyle(GUI.skin.label) { fontSize = fontSize, richText = true };

        float accuracy = shots > 0 ? 100f * hits / shots : 0f;
        string text =
            $"Shots: <b>{shots}</b>   Hits: <b>{hits}</b>   Accuracy: {accuracy:F0}%";
        if (cannon != null)
        {
            text += $"\nNext ball: m = <b>{cannon.NextMass:F2}</b> kg, r = <b>{cannon.NextRadius:F3}</b> m";
            if (shots > 0)
                text += $"\nLast ball: m = {cannon.LastMass:F2} kg, r = {cannon.LastRadius:F3} m";
            text += $"\nElevation: {cannon.Elevation:F1}°   Wind: {cannon.Wind}";
        }
        text += "\nWASD move, Q/E turn, R/F elevation, Space fire";

        Vector2 size = style.CalcSize(new GUIContent(text));
        GUI.Box(new Rect(10, 10, size.x + 20, size.y + 12), GUIContent.none);
        GUI.Label(new Rect(20, 16, size.x, size.y), text, style);
    }
}

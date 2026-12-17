using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Keeps up to <see cref="maxTargets"/> flying targets alive inside a box around this transform.
/// Each target gets random mass, radius and a horizontal velocity across the field.
/// </summary>
public class TargetSpawner : MonoBehaviour
{
    [SerializeField] Target targetPrefab;
    [SerializeField] ScoreBoard scoreBoard;

    [Header("Spawning")]
    [SerializeField] int maxTargets = 4;
    [SerializeField] float spawnInterval = 1.5f;
    [SerializeField] float lifetime = 10f;
    [SerializeField] Vector3 areaSize = new Vector3(24f, 3f, 10f);

    [Header("Target parameters")]
    [SerializeField] Vector2 massRange = new Vector2(1f, 5f);
    [SerializeField] Vector2 radiusRange = new Vector2(0.4f, 1f);
    [SerializeField] Vector2 speedRange = new Vector2(2f, 5f);
    [Tooltip("Max deviation of the flight direction from the spawner's X axis, degrees.")]
    [SerializeField] float directionSpread = 30f;

    readonly List<Target> alive = new List<Target>();
    float cooldown;

    void Update()
    {
        alive.RemoveAll(t => t == null);

        cooldown -= Time.deltaTime;
        if (cooldown > 0f || alive.Count >= maxTargets)
            return;

        alive.Add(Spawn());
        cooldown = spawnInterval;
    }

    Target Spawn()
    {
        Vector3 offset = new Vector3(
            Random.Range(-0.5f, 0.5f) * areaSize.x,
            Random.Range(-0.5f, 0.5f) * areaSize.y,
            Random.Range(-0.5f, 0.5f) * areaSize.z);
        Vector3 position = transform.position + transform.rotation * offset;

        // Fly towards the middle of the area so targets stay in view longer.
        float side = offset.x > 0f ? -1f : 1f;
        Vector3 across = Vector3.ProjectOnPlane(transform.right, Vector3.up).normalized * side;
        Vector3 direction = Quaternion.Euler(0f, Random.Range(-directionSpread, directionSpread), 0f) * across;
        Vector3 velocity = direction * Random.Range(speedRange.x, speedRange.y);

        Target target = Instantiate(targetPrefab, position, Quaternion.identity);
        target.Launch(
            Random.Range(massRange.x, massRange.y),
            Random.Range(radiusRange.x, radiusRange.y),
            velocity, lifetime, scoreBoard);
        return target;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.6f, 0f, 0.8f);
        Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
        Gizmos.DrawWireCube(Vector3.zero, areaSize);
    }
}

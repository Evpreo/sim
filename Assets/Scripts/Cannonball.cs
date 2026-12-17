using UnityEngine;

/// <summary>
/// Lifetime and scoring state of a fired ball. A ball can score at most once,
/// and only while it is still in flight (before touching the ground or any non-target).
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Cannonball : MonoBehaviour
{
    [SerializeField] float maxLifetime = 20f;
    [SerializeField] float lifetimeAfterLanding = 4f;

    Rigidbody body;
    bool landed;
    bool scored;
    bool touchedTarget;
    bool hasPrediction;
    Vector3 predictedLanding;

    public bool CanScore => !landed && !scored;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    void Start()
    {
        Destroy(gameObject, maxLifetime);
    }

    public void SetPredictedLanding(Vector3 point)
    {
        predictedLanding = point;
        hasPrediction = true;
    }

    /// <summary>Returns true exactly once, for the first target this ball hits in flight.</summary>
    public bool TryScore()
    {
        if (!CanScore)
            return false;
        scored = true;
        return true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.GetComponentInParent<Target>() != null)
        {
            touchedTarget = true;
            return;
        }

        if (landed)
            return;
        landed = true;

        if (hasPrediction && !touchedTarget)
        {
            float error = Vector3.Distance(body.position, predictedLanding);
            Debug.Log($"Landed at {body.position}, predicted {predictedLanding}, error {error:F3} m");
        }

        Destroy(gameObject, lifetimeAfterLanding);
    }
}

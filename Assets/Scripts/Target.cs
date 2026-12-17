using UnityEngine;

/// <summary>
/// Flying target: random mass and radius, no gravity, horizontal velocity.
/// A hit is counted once; the target turns red, starts falling and disappears shortly after.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Target : MonoBehaviour
{
    [SerializeField] Color hitColor = new Color(0.9f, 0.15f, 0.1f);
    [SerializeField] float lifetimeAfterHit = 3f;

    [Header("Current parameters")]
    [SerializeField] float mass;
    [SerializeField] float radius;

    Rigidbody body;
    ScoreBoard scoreBoard;

    public bool IsHit { get; private set; }
    public float Mass => mass;
    public float Radius => radius;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    public void Launch(float newMass, float newRadius, Vector3 velocity, float lifetime, ScoreBoard board)
    {
        mass = newMass;
        radius = newRadius;
        scoreBoard = board;

        body.mass = newMass;
        body.useGravity = false;
        body.linearDamping = 0f;
        // A sphere primitive has diameter 1, so the collider radius becomes exactly r.
        transform.localScale = Vector3.one * (2f * newRadius);
        body.linearVelocity = new Vector3(velocity.x, 0f, velocity.z);

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (IsHit || collision.rigidbody == null)
            return;
        if (!collision.rigidbody.TryGetComponent(out Cannonball ball) || !ball.TryScore())
            return;

        IsHit = true;
        body.useGravity = true;
        if (TryGetComponent(out Renderer targetRenderer))
            targetRenderer.material.color = hitColor;

        if (scoreBoard != null)
            scoreBoard.RegisterHit(this);

        Destroy(gameObject, lifetimeAfterHit);
    }
}

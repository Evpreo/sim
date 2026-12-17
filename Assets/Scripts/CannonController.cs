using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// W/A/S/D move the cannon along the world X/Z axes, Q/E turn it around Y,
/// R/F change the barrel elevation, Space fires.
/// Mass and radius of the next ball are rolled once and shared by the preview and the real ball.
/// </summary>
public class CannonController : MonoBehaviour
{
    [Header("Parts")]
    [SerializeField] Transform barrelPivot;
    [SerializeField] Transform muzzle;
    [SerializeField] TrajectoryRenderer trajectory;
    [SerializeField] QuadraticDrag projectilePrefab;
    [SerializeField] ScoreBoard scoreBoard;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float turnSpeed = 60f;
    [SerializeField] float elevationSpeed = 20f;
    [SerializeField, Range(0f, 80f)] float elevation = 20f;

    [Header("Shot")]
    [SerializeField] float muzzleSpeed = 35f;
    [SerializeField] Vector2 massRange = new Vector2(2f, 6f);
    [SerializeField] Vector2 radiusRange = new Vector2(0.1f, 0.2f);

    [Header("Next ball (rolled after every shot)")]
    [SerializeField] float nextMass;
    [SerializeField] float nextRadius;

    [Header("Last fired ball")]
    [SerializeField] float lastMass;
    [SerializeField] float lastRadius;

    Collider[] cannonColliders;

    public float NextMass => nextMass;
    public float NextRadius => nextRadius;
    public float LastMass => lastMass;
    public float LastRadius => lastRadius;
    public float Elevation => elevation;
    public Vector3 Wind => trajectory != null ? trajectory.Wind : Vector3.zero;

    void Awake()
    {
        cannonColliders = GetComponentsInChildren<Collider>();
        if (trajectory != null)
        {
            trajectory.Muzzle = muzzle;
            trajectory.DragModel = projectilePrefab;
        }
    }

    void Start()
    {
        ApplyElevation();
        RollNextBall();
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
            HandleInput(keyboard);

        ApplyElevation();
        if (trajectory != null)
            trajectory.MuzzleSpeed = muzzleSpeed;

        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            Fire();
    }

    void HandleInput(Keyboard keyboard)
    {
        Vector3 move = Vector3.zero;
        if (keyboard.wKey.isPressed) move.z += 1f;
        if (keyboard.sKey.isPressed) move.z -= 1f;
        if (keyboard.dKey.isPressed) move.x += 1f;
        if (keyboard.aKey.isPressed) move.x -= 1f;
        if (move != Vector3.zero)
            transform.position += move.normalized * (moveSpeed * Time.deltaTime);

        float turn = 0f;
        if (keyboard.eKey.isPressed) turn += 1f;
        if (keyboard.qKey.isPressed) turn -= 1f;
        if (turn != 0f)
            transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f, Space.World);

        float pitch = 0f;
        if (keyboard.rKey.isPressed) pitch += 1f;
        if (keyboard.fKey.isPressed) pitch -= 1f;
        if (pitch != 0f)
            elevation = Mathf.Clamp(elevation + pitch * elevationSpeed * Time.deltaTime, 0f, 80f);
    }

    void ApplyElevation()
    {
        if (barrelPivot != null)
            barrelPivot.localRotation = Quaternion.Euler(-elevation, 0f, 0f);
    }

    void Fire()
    {
        // Make sure the preview reflects the exact launch state of this frame.
        if (trajectory != null)
            trajectory.Rebuild();

        QuadraticDrag ball = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        ball.SetPhysicalParams(nextMass, nextRadius);
        ball.Wind = trajectory != null ? trajectory.Wind : Vector3.zero;

        Rigidbody body = ball.GetComponent<Rigidbody>();
        body.linearVelocity = muzzle.forward * muzzleSpeed;
        body.angularVelocity = Vector3.zero;

        foreach (Collider ballCollider in ball.GetComponentsInChildren<Collider>())
        foreach (Collider cannonCollider in cannonColliders)
            Physics.IgnoreCollision(ballCollider, cannonCollider);

        if (ball.TryGetComponent(out Cannonball cannonball) && trajectory != null && trajectory.HasLandingPoint)
            cannonball.SetPredictedLanding(trajectory.LandingPoint);

        lastMass = nextMass;
        lastRadius = nextRadius;
        Debug.Log($"Shot: m = {lastMass:F2} kg, r = {lastRadius:F3} m");
        if (scoreBoard != null)
            scoreBoard.RegisterShot();

        RollNextBall();
    }

    void RollNextBall()
    {
        nextMass = Random.Range(massRange.x, massRange.y);
        nextRadius = Random.Range(radiusRange.x, radiusRange.y);
        if (trajectory != null)
            trajectory.SetProjectileParams(nextMass, nextRadius);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class DroneController : MonoBehaviour
{
    [Header("Thrust Settings")]
    public float climbForce = 1400f;    // Extra upward thrust when pressing W (N)
    public float descendForce = 500f;   // Thrust reduction when pressing S (N)

    [Header("Tilt Settings")]
    public float tiltSpeed = 45f;       // Degrees per second when pressing arrow keys
    public float maxTiltAngle = 25f;    // Maximum tilt angle in degrees
    public bool autoLevel = true;       // Smoothly return to level when arrow keys are released
    public float levelSpeed = 35f;      // Return-to-level speed (degrees per second)

    [Header("Validation")]
    public bool logPhysics = false;

    private Rigidbody rb;
    private ElasticRope attachedRope;
    private float pitchAngle = 0f;      // Rotation around X-axis (forward / backward)
    private float rollAngle = 0f;       // Rotation around Z-axis (left / right)
    private float logTimer = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Keep the drone from flipping over due to swinging cargo
        rb.freezeRotation = true;

        // Find the rope if one is pulling on this drone, so hover compensates for the empty rope's weight
        ElasticRope rope = FindFirstObjectByType<ElasticRope>();
        if (rope != null && rope.droneRigidbody == rb)
        {
            attachedRope = rope;
        }
    }

    void FixedUpdate()
    {
        Keyboard kb = Keyboard.current;
        if (kb == null) return;

        // 1. Read tilt input (Arrow keys)
        float pitchInput = 0f;
        if (kb.upArrowKey.isPressed) pitchInput += 1f;
        if (kb.downArrowKey.isPressed) pitchInput -= 1f;

        float rollInput = 0f;
        if (kb.rightArrowKey.isPressed) rollInput += 1f;
        if (kb.leftArrowKey.isPressed) rollInput -= 1f;

        // Update pitch angle (positive X rotation tilts forward -> accelerates along +Z)
        if (pitchInput != 0f)
        {
            pitchAngle += pitchInput * tiltSpeed * Time.fixedDeltaTime;
        }
        else if (autoLevel)
        {
            pitchAngle = Mathf.MoveTowards(pitchAngle, 0f, levelSpeed * Time.fixedDeltaTime);
        }

        // Update roll angle (in Unity's left-handed axes, negative Z rotation tilts right -> accelerates along +X)
        if (rollInput != 0f)
        {
            rollAngle -= rollInput * tiltSpeed * Time.fixedDeltaTime;
        }
        else if (autoLevel)
        {
            rollAngle = Mathf.MoveTowards(rollAngle, 0f, levelSpeed * Time.fixedDeltaTime);
        }

        pitchAngle = Mathf.Clamp(pitchAngle, -maxTiltAngle, maxTiltAngle);
        rollAngle = Mathf.Clamp(rollAngle, -maxTiltAngle, maxTiltAngle);

        // Apply rotation to the Rigidbody
        Quaternion targetRotation = Quaternion.Euler(pitchAngle, 0f, rollAngle);
        rb.MoveRotation(targetRotation);

        // 2. Altitude stabilisation: thrust = (m * g) / cos(angle)
        Vector3 droneUp = targetRotation * Vector3.up;
        float angleDeg = Vector3.Angle(Vector3.up, droneUp);
        float angleRad = angleDeg * Mathf.Deg2Rad;
        float cosAngle = Mathf.Max(0.2f, Mathf.Cos(angleRad));

        float gravity = Mathf.Abs(Physics.gravity.y);
        float totalMass = rb.mass + (attachedRope != null ? attachedRope.GetAttachedRopeMass() : 0f);
        float hoverThrust = (totalMass * gravity) / cosAngle;

        // 3. Apply W / S thrust changes along the drone's local up direction
        float appliedThrust = hoverThrust;
        if (kb.wKey.isPressed)
        {
            appliedThrust += climbForce;
        }
        else if (kb.sKey.isPressed)
        {
            appliedThrust = Mathf.Max(0f, appliedThrust - descendForce);
        }

        rb.AddForce(droneUp * appliedThrust);

        // Optional validation logging
        if (logPhysics)
        {
            logTimer += Time.fixedDeltaTime;
            if (logTimer >= 0.5f)
            {
                logTimer = 0f;
                Debug.Log(
                    "Altitude Y: " + transform.position.y.ToString("F2") + " m | " +
                    "Vel Y: " + rb.linearVelocity.y.ToString("F2") + " m/s | " +
                    "Tilt: " + angleDeg.ToString("F1") + " deg | " +
                    "Hover Thrust (mg/cos): " + hoverThrust.ToString("F1") + " N | " +
                    "Applied Thrust: " + appliedThrust.ToString("F1") + " N"
                );
            }
        }
    }
}

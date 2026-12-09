using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class ElasticRope : MonoBehaviour
{
    [Header("Rope Vertices (Top to Bottom)")]
    public Rigidbody[] vertices;

    [Header("Spring Settings (Hooke's Law)")]
    public float springConstant = 1000f;   // k (N/m)
    public float restLength = 0.5f;        // Natural length between two adjacent vertices (m)
    public float maxBreakingForce = 1500f; // Breaking limit (N)

    [Header("Drone Connection (Optional for Part 3, assign in Part 5)")]
    public Rigidbody droneRigidbody;

    [Header("Runtime Info (Read Only)")]
    public float currentMaxForce = 0f;
    public bool isBroken = false;

    [Header("Validation")]
    public bool logValidation = false;

    private LineRenderer lineRenderer;
    private bool[] linkBroken;
    private int brokenIndex = -1;
    private float logTimer = 0f;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();

        // If vertices array was not filled manually in the Inspector, collect all child Rigidbodies
        if (vertices == null || vertices.Length == 0)
        {
            vertices = GetComponentsInChildren<Rigidbody>();
        }

        if (vertices.Length < 2)
        {
            Debug.LogWarning("ElasticRope needs at least 2 vertices with Rigidbodies.");
            return;
        }

        // Top vertex is static/fixed (attached to drone)
        vertices[0].isKinematic = true;

        // Automatically line up all movable vertices straight underneath the top vertex on start
        for (int i = 1; i < vertices.Length; i++)
        {
            vertices[i].position = vertices[0].position + Vector3.down * (restLength * i);
            vertices[i].linearVelocity = Vector3.zero;
        }

        linkBroken = new bool[vertices.Length - 1];
        lineRenderer.positionCount = vertices.Length;
    }

    void FixedUpdate()
    {
        if (vertices == null || vertices.Length < 2) return;

        float largestForce = 0f;

        // Loop through every adjacent pair of vertices
        for (int i = 0; i < vertices.Length - 1; i++)
        {
            if (linkBroken[i]) continue;

            Vector3 diff = vertices[i + 1].position - vertices[i].position;
            float distance = diff.magnitude;

            if (distance < 0.0001f) continue;

            // Hooke's law: F = k * (distance - restLength)
            float stretch = distance - restLength;
            float forceMagnitude = springConstant * stretch;
            Vector3 direction = diff / distance;

            // Tension magnitude for breaking check and HUD display
            float tension = Mathf.Max(0f, forceMagnitude);
            if (tension > largestForce)
            {
                largestForce = tension;
            }

            // Check if the force exceeds the rope's breaking limit
            if (tension > maxBreakingForce)
            {
                linkBroken[i] = true;
                if (!isBroken)
                {
                    isBroken = true;
                    brokenIndex = i;
                    Debug.Log("Rope broke at link " + i + "! Force: " + tension.ToString("F1") + " N");
                }
                continue;
            }

            Vector3 force = direction * forceMagnitude;

            // Newton's third law: equal and opposite forces
            // Exception: top vertex (i == 0) is fixed, so do not apply spring force to it
            if (i > 0)
            {
                vertices[i].AddForce(force);
            }
            else if (droneRigidbody != null)
            {
                // Transfer the downward pull of the rope (and crates) to the drone
                droneRigidbody.AddForce(force);
            }

            vertices[i + 1].AddForce(-force);
        }

        currentMaxForce = largestForce;

        // Optional validation logging once per second
        if (logValidation)
        {
            logTimer += Time.fixedDeltaTime;
            if (logTimer >= 1f)
            {
                logTimer = 0f;
                LogRopeInfo();
            }
        }
    }

    void LateUpdate()
    {
        if (vertices == null || vertices.Length < 2) return;

        // Draw only the upper intact part of the rope if it has broken
        int count = isBroken ? (brokenIndex + 1) : vertices.Length;
        lineRenderer.positionCount = count;

        for (int i = 0; i < count; i++)
        {
            lineRenderer.SetPosition(i, vertices[i].position);
        }
    }

    void LogRopeInfo()
    {
        float topDist = Vector3.Distance(vertices[0].position, vertices[1].position);
        float bottomDist = Vector3.Distance(vertices[vertices.Length - 2].position, vertices[vertices.Length - 1].position);
        float topStretch = topDist - restLength;

        float g = Mathf.Abs(Physics.gravity.y);
        float expectedStretch = (vertices.Length - 1) * vertices[1].mass * g / springConstant;

        Debug.Log(
            "Top link dist: " + topDist.ToString("F3") + " m | " +
            "Bottom link dist: " + bottomDist.ToString("F3") + " m | " +
            "Top stretch: " + topStretch.ToString("F4") + " m (Expected no crate: " + expectedStretch.ToString("F4") + " m) | " +
            "Max Force: " + currentMaxForce.ToString("F1") + " N"
        );
    }

    // Total mass of movable rope spheres currently still hanging from the drone
    public float GetAttachedRopeMass()
    {
        if (vertices == null || linkBroken == null || vertices.Length < 2) return 0f;

        float totalMass = 0f;
        for (int i = 1; i < vertices.Length; i++)
        {
            if (linkBroken[i - 1]) break;
            if (vertices[i] != null)
            {
                totalMass += vertices[i].mass;
            }
        }
        return totalMass;
    }
}

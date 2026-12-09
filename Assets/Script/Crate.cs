using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Crate : MonoBehaviour
{
    public static List<Crate> allCrates = new List<Crate>();

    [Header("State")]
    public bool isAttached = false;
    public bool isDelivered = false;

    [Header("Water Floating")]
    public WaterWaves waterWaves;
    public WaterMesh waterMesh;
    public float buoyancyStrength = 18f;
    public float waterDrag = 2.5f;

    [HideInInspector]
    public Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.solverIterations = 12;
    }

    void OnEnable()
    {
        if (!allCrates.Contains(this))
        {
            allCrates.Add(this);
        }
    }

    void OnDisable()
    {
        allCrates.Remove(this);
    }

    void FixedUpdate()
    {
        // Only float on the lake when not attached to the magnet
        if (isAttached || waterWaves == null) return;

        // Check if crate is above the water surface area
        if (waterMesh != null)
        {
            Vector3 waterCenter = waterMesh.transform.position;
            float halfW = waterMesh.width * 0.5f;
            float halfL = waterMesh.length * 0.5f;

            if (Mathf.Abs(transform.position.x - waterCenter.x) > halfW ||
                Mathf.Abs(transform.position.z - waterCenter.z) > halfL)
            {
                return;
            }
        }

        float waterY = waterWaves.GetWaveHeight(transform.position.x);
        float depth = waterY - transform.position.y;

        if (depth > 0f)
        {
            // Push crate upward to float on the waves
            rb.AddForce(Vector3.up * (depth * buoyancyStrength * rb.mass));
            // Water resistance so crates do not bounce endlessly
            rb.AddForce(-rb.linearVelocity * (waterDrag * rb.mass));
        }
    }
}

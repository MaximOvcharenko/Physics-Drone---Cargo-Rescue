using System.Collections.Generic;
using UnityEngine;

public class Whirlwind : MonoBehaviour
{
    [Header("Droplet Spawning")]
    public GameObject dropletPrefab;      // Small sphere prefab with Rigidbody (NO Collider!)
    public float spawnRate = 25f;         // Droplets spawned per second
    public float dropletLifetime = 4f;    // Seconds before droplet is destroyed
    public float initialSpeed = 4f;       // Launch speed upward
    public float coneAngle = 25f;         // Upward cone half-angle in degrees

    [Header("Whirlwind Forces (for 1 kg droplets)")]
    public float linearDamping = 1f;      // Air resistance on droplet Rigidbody (1/s)
    public float liftForce = 12f;         // Constant upward force (> m*g = 9.81 N)
    public float baseWindForce = 1f;      // F0: tangential wind force at water level (N)
    public float windHeightFactor = 1.5f; // b: extra tangential force per metre of height (N/m)
    public float inwardForce = 10f;       // Centripetal force towards vertical axis (N)

    private List<Rigidbody> droplets = new List<Rigidbody>();
    private float spawnTimer = 0f;

    void Update()
    {
        if (dropletPrefab == null || spawnRate <= 0f) return;

        spawnTimer += Time.deltaTime;
        float interval = 1f / spawnRate;

        while (spawnTimer >= interval)
        {
            spawnTimer -= interval;
            SpawnDroplet();
        }
    }

    void SpawnDroplet()
    {
        GameObject obj = Instantiate(dropletPrefab, transform.position, Quaternion.identity);
        Destroy(obj, dropletLifetime);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb == null) return;

        rb.linearDamping = linearDamping;

        // Random direction inside an upward cone
        float tilt = Random.Range(0f, coneAngle) * Mathf.Deg2Rad;
        float azimuth = Random.Range(0f, 2f * Mathf.PI);

        Vector3 startDir = new Vector3(
            Mathf.Sin(tilt) * Mathf.Cos(azimuth),
            Mathf.Cos(tilt),
            Mathf.Sin(tilt) * Mathf.Sin(azimuth)
        );

        rb.linearVelocity = startDir * initialSpeed;
        droplets.Add(rb);
    }

    void FixedUpdate()
    {
        Vector3 emitterPos = transform.position;

        // Iterate backwards so we can remove destroyed droplets safely
        for (int i = droplets.Count - 1; i >= 0; i--)
        {
            Rigidbody rb = droplets[i];
            if (rb == null)
            {
                droplets.RemoveAt(i);
                continue;
            }

            // Position relative to the whirlwind's vertical axis
            float x = rb.position.x - emitterPos.x;
            float z = rb.position.z - emitterPos.z;
            float h = Mathf.Max(0f, rb.position.y - emitterPos.y);
            float r = Mathf.Sqrt(x * x + z * z);

            // 1. Lift force straight up
            rb.AddForce(Vector3.up * liftForce);

            if (r > 0.05f)
            {
                // 2. Tangential wind round the axis: (-z, 0, x) / r with magnitude F0 + b * h
                Vector3 tangentDir = new Vector3(-z / r, 0f, x / r);
                float windMag = baseWindForce + windHeightFactor * h;
                rb.AddForce(tangentDir * windMag);

                // 3. Inward force towards the axis: -(x, 0, z) / r
                Vector3 inwardDir = new Vector3(-x / r, 0f, -z / r);
                rb.AddForce(inwardDir * inwardForce);
            }
        }
    }
}

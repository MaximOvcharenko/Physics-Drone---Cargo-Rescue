using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class WaterWaves : MonoBehaviour
{
    public float amplitude = 0.3f;
    public float frequency = 0.5f;
    public float wavelength = 6f;

    [Header("Validation")]
    public bool logVertexHeight = false;
    public int trackedVertexIndex = 0;

    private Mesh mesh;
    private Vector3[] baseVertices;
    private Vector3[] displacedVertices;

    void Start()
    {
        mesh = GetComponent<MeshFilter>().mesh;
        baseVertices = mesh.vertices;
        displacedVertices = new Vector3[baseVertices.Length];
    }

    void Update()
    {
        if (mesh == null || wavelength <= 0.001f) return;

        float time = Time.time;

        for (int i = 0; i < baseVertices.Length; i++)
        {
            Vector3 v = baseVertices[i];

            // Simple harmonic wave along X: y = A * sin(2*pi * (x / lambda - f * t))
            float phase = 2f * Mathf.PI * (v.x / wavelength - frequency * time);
            v.y = amplitude * Mathf.Sin(phase);

            displacedVertices[i] = v;
        }

        mesh.vertices = displacedVertices;
        mesh.RecalculateNormals();

        if (logVertexHeight && displacedVertices.Length > 0)
        {
            int index = Mathf.Clamp(trackedVertexIndex, 0, displacedVertices.Length - 1);
            Debug.Log("Time: " + time.ToString("F2") + " s | Vertex Y: " + displacedVertices[index].y.ToString("F3") + " m");
        }
    }

    // Returns the water surface Y height in world space at a given world X position
    public float GetWaveHeight(float worldX)
    {
        if (wavelength <= 0.001f) return transform.position.y;

        float localX = worldX - transform.position.x;
        float phase = 2f * Mathf.PI * (localX / wavelength - frequency * Time.time);
        return transform.position.y + amplitude * Mathf.Sin(phase);
    }
}

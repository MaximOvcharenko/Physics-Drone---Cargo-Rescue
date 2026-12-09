using System.Collections.Generic;
using UnityEngine;

public class CrateSpawner : MonoBehaviour
{
    [Header("References")]
    public GameObject cratePrefab;
    public WaterMesh waterMesh;
    public WaterWaves waterWaves;
    public GameManager gameManager;

    [Header("Crate Counts")]
    public int lightCount = 2;   // 10 kg
    public int mediumCount = 2;  // 50 kg
    public int heavyCount = 2;   // 100 kg

    [Header("Weight Classes (kg)")]
    public float lightMass = 10f;
    public float mediumMass = 50f;
    public float heavyMass = 100f;

    [Header("Crate Colours")]
    public Color lightColor = Color.green;
    public Color mediumColor = Color.yellow;
    public Color heavyColor = Color.red;

    [Header("Spawn Area")]
    public float spawnMargin = 4f;
    public float minSpacing = 3f;

    private List<Vector3> usedPositions = new List<Vector3>();

    void Start()
    {
        if (cratePrefab == null || waterMesh == null)
        {
            Debug.LogWarning("CrateSpawner is missing cratePrefab or waterMesh!");
            return;
        }

        SpawnGroup(lightCount, lightMass, lightColor, "Crate_10kg");
        SpawnGroup(mediumCount, mediumMass, mediumColor, "Crate_50kg");
        SpawnGroup(heavyCount, heavyMass, heavyColor, "Crate_100kg");

        int total = lightCount + mediumCount + heavyCount;
        if (gameManager != null)
        {
            gameManager.SetTotalCrates(total);
        }
    }

    void SpawnGroup(int count, float mass, Color color, string namePrefix)
    {
        for (int i = 0; i < count; i++)
        {
            Vector3 pos = GetRandomWaterPosition();
            GameObject obj = Instantiate(cratePrefab, pos, Quaternion.identity);
            obj.name = namePrefix + "_" + (i + 1);

            Rigidbody rb = obj.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.mass = mass;
            }

            // Set visual colour for this weight class
            Renderer rend = obj.GetComponentInChildren<Renderer>();
            if (rend != null)
            {
                rend.material.color = color;
            }

            Crate crate = obj.GetComponent<Crate>();
            if (crate != null)
            {
                crate.waterMesh = waterMesh;
                crate.waterWaves = waterWaves;
            }
        }
    }

    Vector3 GetRandomWaterPosition()
    {
        Vector3 center = waterMesh.transform.position;
        float halfW = Mathf.Max(1f, waterMesh.width * 0.5f - spawnMargin);
        float halfL = Mathf.Max(1f, waterMesh.length * 0.5f - spawnMargin);

        Vector3 chosenPos = center;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            float x = center.x + Random.Range(-halfW, halfW);
            float z = center.z + Random.Range(-halfL, halfL);
            float y = (waterWaves != null) ? waterWaves.GetWaveHeight(x) : center.y;

            Vector3 candidate = new Vector3(x, y, z);

            bool tooClose = false;
            for (int i = 0; i < usedPositions.Count; i++)
            {
                if (Vector3.Distance(candidate, usedPositions[i]) < minSpacing)
                {
                    tooClose = true;
                    break;
                }
            }

            chosenPos = candidate;
            if (!tooClose) break;
        }

        usedPositions.Add(chosenPos);
        return chosenPos;
    }
}

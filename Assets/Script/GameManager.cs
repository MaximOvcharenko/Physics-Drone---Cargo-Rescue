using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // Shared across scenes so the Mission Completed scene can show the total time
    public static float finalCompletionTime = 0f;

    [Header("Gameplay References")]
    public ElasticRope rope;
    public RopeMagnet magnet;

    [Header("HUD Text (TextMeshPro)")]
    public TMP_Text forceText;
    public TMP_Text cratesText;
    public TMP_Text timerText;
    public TMP_Text magnetText;

    [Header("Scenes")]
    public string missionCompletedScene = "MissionCompleted";
    public string gameOverScene = "GameOver";
    public float gameOverDelay = 2.5f;

    private int totalCrates = 0;
    private int deliveredCrates = 0;
    private float elapsedTime = 0f;
    private bool gameEnded = false;
    private bool ropeBreakTriggered = false;
    private float brokenTimer = 0f;

    void Start()
    {
        finalCompletionTime = 0f;
        UpdateCratesUI();
    }

    public void SetTotalCrates(int count)
    {
        totalCrates = count;
        UpdateCratesUI();
    }

    public void OnCrateDelivered()
    {
        if (gameEnded) return;

        deliveredCrates++;
        UpdateCratesUI();

        if (totalCrates > 0 && deliveredCrates >= totalCrates)
        {
            gameEnded = true;
            finalCompletionTime = elapsedTime;
            SceneManager.LoadScene(missionCompletedScene);
        }
    }

    void Update()
    {
        if (gameEnded) return;

        // Fallback if crates were placed manually instead of via CrateSpawner
        if (totalCrates == 0 && Crate.allCrates.Count > 0)
        {
            totalCrates = Crate.allCrates.Count;
            UpdateCratesUI();
        }

        elapsedTime += Time.deltaTime;

        // Update HUD: Rope Force (in Newtons)
        if (rope != null && forceText != null)
        {
            forceText.text = "Force: " + rope.currentMaxForce.ToString("F1") + " N / Max: " + rope.maxBreakingForce.ToString("F1") + " N";

            float ratio = rope.maxBreakingForce > 0f ? (rope.currentMaxForce / rope.maxBreakingForce) : 0f;
            if (ratio > 0.8f)
                forceText.color = Color.red;
            else if (ratio > 0.5f)
                forceText.color = Color.yellow;
            else
                forceText.color = Color.white;
        }

        // Update HUD: Timer
        if (timerText != null)
        {
            timerText.text = "Time: " + elapsedTime.ToString("F1") + " s";
        }

        // Update HUD: Magnet status
        if (magnet != null && magnetText != null)
        {
            magnetText.text = magnet.magnetOn ? "Magnet: ON (Space)" : "Magnet: OFF (Space)";
        }

        // Check if rope broke -> wait a short delay then load Game Over scene
        if (rope != null && rope.isBroken)
        {
            if (!ropeBreakTriggered)
            {
                ropeBreakTriggered = true;
                brokenTimer = 0f;
            }

            brokenTimer += Time.deltaTime;
            if (brokenTimer >= gameOverDelay)
            {
                gameEnded = true;
                SceneManager.LoadScene(gameOverScene);
            }
        }
    }

    void UpdateCratesUI()
    {
        if (cratesText != null)
        {
            cratesText.text = "Crates: " + deliveredCrates + " / " + totalCrates;
        }
    }
}

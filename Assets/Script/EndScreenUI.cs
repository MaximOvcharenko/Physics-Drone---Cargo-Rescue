using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class EndScreenUI : MonoBehaviour
{
    public TMP_Text timeResultText;
    public string gameplaySceneName = "SampleScene";

    void Start()
    {
        if (timeResultText != null)
        {
            timeResultText.text = "Total Time: " + GameManager.finalCompletionTime.ToString("F2") + " s";
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(gameplaySceneName);
    }
}

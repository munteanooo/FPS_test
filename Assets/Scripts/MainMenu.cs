using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TMP_Text highScoreUI;
    private string newGameScene = "SampleScene";

    void Start()
    {
        if (SaveLoadManager.Instance != null && highScoreUI != null)
        {
            int highScore = SaveLoadManager.Instance.LoadRounds();
            highScoreUI.text = $"Top Rounds Survived: {highScore}";
        }
    }

    public void StartNewGame()
    {
        SceneManager.LoadScene(newGameScene);
    }

    public void ExitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

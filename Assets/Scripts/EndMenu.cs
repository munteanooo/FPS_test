using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EndMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text highScoreTMP;   // folosit pentru Win/Lose și scor
    [SerializeField] private string gameSceneName = "SampleScene";

    void Start()
    {
        if (highScoreTMP == null)
        {
            Debug.LogError("TMP_Text nu este legat în Inspector!");
            return;
        }

        if (SaveLoadManager.Instance != null)
        {
            bool lastWin = SaveLoadManager.Instance.LoadLastResult();
            int rounds = SaveLoadManager.Instance.LoadRounds();

            // Afișăm Win sau Lose + scor
            highScoreTMP.text = lastWin
                ? $"YOU WIN!\nRounds Survived: {rounds}"
                : $"YOU LOSE!\nRounds Survived: {rounds}";
        }
        else
        {
            highScoreTMP.text = "RESULT UNKNOWN";
        }
    }

    // Apelat doar de butonul Restart
    public void RestartGame()
    {
        if (!string.IsNullOrEmpty(gameSceneName))
            SceneManager.LoadScene(gameSceneName);
    }

    // Apelat doar de butonul Exit
    public void ExitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}

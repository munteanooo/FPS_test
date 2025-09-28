using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    public static SaveLoadManager Instance { get; private set; }

    private string roundsKey = "RoundsSurvived";
    private string lastResultKey = "LastResult"; // 1 = win, 0 = lose

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Salvează scorul (rundele supraviețuite)
    public void SaveRounds(int rounds)
    {
        PlayerPrefs.SetInt(roundsKey, rounds);
        PlayerPrefs.Save();
    }

    // Încarcă scorul
    public int LoadRounds()
    {
        return PlayerPrefs.GetInt(roundsKey, 0);
    }

    // Salvează ultimul rezultat (true = win, false = lose)
    public void SaveLastResult(bool win)
    {
        PlayerPrefs.SetInt(lastResultKey, win ? 1 : 0);
        PlayerPrefs.Save();
    }

    // Încarcă ultimul rezultat
    public bool LoadLastResult()
    {
        return PlayerPrefs.GetInt(lastResultKey, 0) == 1;
    }
}

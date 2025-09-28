using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public int HP = 100;
    public GameObject bloodyScreen;

    [HideInInspector]
    public int roundsSurvived; // nu inițializăm la 0 aici

    private string mainMenuScene = "MainMenu";

    void Start()
    {
        // Nu reseta roundsSurvived aici
        // roundsSurvived va rămâne ce a fost salvat sau 0 dacă e primul joc
    }

    public void TakeDamage(int damageAmount)
    {
        HP -= damageAmount;

        if (HP <= 0)
            PlayerLose();
        else
            StartCoroutine(BloodyScreenEffect());
    }

    private IEnumerator BloodyScreenEffect()
    {
        if (!bloodyScreen.activeInHierarchy)
            bloodyScreen.SetActive(true);

        yield return new WaitForSeconds(0.5f);

        if (bloodyScreen.activeInHierarchy)
            bloodyScreen.SetActive(false);
    }

    public void OnEnemyKilled()
    {
        roundsSurvived++; // doar când ucizi efectiv un inamic

        // verificăm dacă mai există inamici
        EnemyAI[] enemies = FindObjectsOfType<EnemyAI>();
        foreach (var e in enemies)
        {
            if (e.HP > 0)
                return; // mai există inamici, nu câștigăm încă
        }

        // toți inamicii sunt morți
        PlayerWin();
    }

    private void PlayerWin()
    {
        SaveProgress(true);
        UnityEngine.SceneManagement.SceneManager.LoadScene("EndMenu");
    }

    private void PlayerLose()
    {
        SaveProgress(false);
        UnityEngine.SceneManagement.SceneManager.LoadScene("EndMenu");
    }

    private void SaveProgress(bool win)
    {
        if (SaveLoadManager.Instance != null)
        {
            SaveLoadManager.Instance.SaveRounds(roundsSurvived);
            SaveLoadManager.Instance.SaveLastResult(win);
        }
    }

    private void LoadMainMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(mainMenuScene);
    }
}

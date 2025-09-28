using UnityEngine;
using TMPro;

public class AmmoManager : MonoBehaviour
{
    public static AmmoManager Instance;

    [Header("UI")]
    public TMP_Text ammoText; // legi aici textul din HUD

    private int currentAmmo;
    private int maxAmmo = 30; // exemplu

    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    private void Start()
    {
        currentAmmo = maxAmmo;
        UpdateUI();
    }

    public void UseAmmo()
    {
        if (currentAmmo > 0)
        {
            currentAmmo--;
            UpdateUI();
        }
    }

    public void Reload()
    {
        currentAmmo = maxAmmo;
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (ammoText != null)
            ammoText.text = currentAmmo + " / " + maxAmmo;
    }
}

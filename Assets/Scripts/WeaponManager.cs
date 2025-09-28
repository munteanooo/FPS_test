using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance { get; private set; }

    public List<GameObject> weaponSlots;
    private int currentWeaponIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Start()
    {
        // Activează arma inițială
        if (weaponSlots.Count > 0)
        {
            SetActiveWeapon(0);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) && weaponSlots.Count > 0)
        {
            SetActiveWeapon(0);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2) && weaponSlots.Count > 1)
        {
            SetActiveWeapon(1);
        }

        // Opțional: scroll mouse pentru schimbare rapidă
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            NextWeapon();
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            PreviousWeapon();
        }
    }

    public void SetActiveWeapon(int index)
    {
        if (index < 0 || index >= weaponSlots.Count) return;

        for (int i = 0; i < weaponSlots.Count; i++)
        {
            bool isActive = (i == index);
            weaponSlots[i].SetActive(isActive);

            Weapon weapon = weaponSlots[i].GetComponentInChildren<Weapon>();
            if (weapon != null)
            {
                weapon.isActiveWeapon = isActive;
            }
        }

        currentWeaponIndex = index;
    }


    private void NextWeapon()
    {
        int nextIndex = (currentWeaponIndex + 1) % weaponSlots.Count;
        SetActiveWeapon(nextIndex);
    }

    private void PreviousWeapon()
    {
        int prevIndex = (currentWeaponIndex - 1 + weaponSlots.Count) % weaponSlots.Count;
        SetActiveWeapon(prevIndex);
    }
}

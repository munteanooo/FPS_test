using UnityEngine;

public class InteractionManager : MonoBehaviour
{
    public static InteractionManager Instance { get; private set; }

    private Weapon hoveredWeapon = null;
    private Camera playerCamera;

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

    private void Update()
    {
        // Asigură-te că avem referință la cameră
        if (playerCamera == null)
        {
            if (Camera.main != null)
                playerCamera = Camera.main;
            else
                return; // dacă nu există cameră, ieșim din Update
        }

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 3f)) // max 3 metri
        {
            GameObject objectHitByRaycast = hit.transform.gameObject;

            Weapon weapon = objectHitByRaycast.GetComponent<Weapon>();

            if (weapon != null)
            {
                // activează outline pe arma vizată
                if (hoveredWeapon != weapon)
                {
                    ClearHoveredWeapon();
                    hoveredWeapon = weapon;

                    Outline outline = hoveredWeapon.GetComponent<Outline>();
                    if (outline != null)
                        outline.enabled = true;
                }

                // schimbă pe arma respectivă
                if (Input.GetKeyDown(KeyCode.F))
                {
                    if (WeaponManager.Instance != null)
                    {
                        int index = WeaponManager.Instance.weaponSlots.IndexOf(weapon.gameObject.transform.parent.gameObject);
                        if (index >= 0)
                            WeaponManager.Instance.SetActiveWeapon(index);
                    }
                }
            }
            else
            {
                ClearHoveredWeapon();
            }
        }
        else
        {
            ClearHoveredWeapon();
        }
    }

    private void ClearHoveredWeapon()
    {
        if (hoveredWeapon != null)
        {
            Outline outline = hoveredWeapon.GetComponent<Outline>();
            if (outline != null)
                outline.enabled = false;

            hoveredWeapon = null;
        }
    }
}

using System.Collections;
using UnityEngine;
using TMPro;

public class Weapon : MonoBehaviour
{
    public bool isActiveWeapon;

    [Header("Shooting Settings")]
    public bool isShooting, readyToShoot;
    private bool allowReset = true;
    public float shootingDelay = 0.2f;
    public int bulletsPerBurst = 3;
    private int burstBulletsLeft;
    public float spreadIntensity;

    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public float bulletVelocity = 30f;
    public float bulletPrefabLifeTime = 3f;

    [Header("Effects & Animator")]
    public GameObject muzzleEffect;
    internal Animator animator;

    [Header("Reload")]
    public float reloadTime = 2f;
    public int magazineSize = 12;
    public int bulletsLeft;
    public bool isReloading;

    public enum WeaponModel { Pistol1911, AK74 }
    public WeaponModel thisWeaponModel;

    public enum ShootingMode { Single, Burst, Auto }
    public ShootingMode currentShootingMode;

    private void Awake()
    {
        readyToShoot = true;
        burstBulletsLeft = bulletsPerBurst;
        animator = GetComponent<Animator>();
        bulletsLeft = magazineSize;
    }

    private void OnEnable()
    {
        if (bulletsLeft <= 0) bulletsLeft = magazineSize;
    }

    private void Update()
    {
        if (!isActiveWeapon) return;

        if (bulletsLeft == 0 && isShooting && SoundManager.Instance != null)
        {
            SoundManager.Instance.emptyMagazineSound1911?.Play();
        }

        // Setare isShooting
        if (currentShootingMode == ShootingMode.Auto)
            isShooting = Input.GetKey(KeyCode.Mouse0);
        else
            isShooting = Input.GetKeyDown(KeyCode.Mouse0);

        // Reload manual
        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !isReloading)
        {
            Reload();
        }

        // Tragere arma
        if (readyToShoot && isShooting && bulletsLeft > 0 && !isReloading)
        {
            burstBulletsLeft = bulletsPerBurst;
            FireWeapon();
        }

        // Actualizare UI muniție
        if (AmmoManager.Instance != null && AmmoManager.Instance.ammoText != null)
        {
            if (bulletsPerBurst > 0)
                AmmoManager.Instance.ammoText.text = $"{bulletsLeft} / {magazineSize}/{magazineSize / bulletsPerBurst}";
            else
                AmmoManager.Instance.ammoText.text = $"{bulletsLeft} / {magazineSize}";
        }
    }

    private void FireWeapon()
    {
        if (bulletsLeft <= 0) return;

        bulletsLeft--;

        // Efect muștiuc
        muzzleEffect?.GetComponent<ParticleSystem>()?.Play();

        // Animator
        animator?.SetTrigger("RECOIL");

        // Sunet tragere
        SoundManager.Instance?.PlayShootingSound(thisWeaponModel);

        readyToShoot = false;

        // Direcție cu spread
        Vector3 shootingDirection = CalculateDirectionAndSpread().normalized;

        // Instantiate bullet
        if (bulletPrefab != null && bulletSpawn != null)
        {
            GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
            bullet.transform.forward = shootingDirection;
            if (bullet.TryGetComponent<Rigidbody>(out Rigidbody rb))
                rb.AddForce(shootingDirection * bulletVelocity, ForceMode.Impulse);
            StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifeTime));
        }

        if (allowReset)
        {
            Invoke(nameof(ResetShot), shootingDelay);
            allowReset = false;
        }

        // Burst mode
        if (currentShootingMode == ShootingMode.Burst && burstBulletsLeft > 1)
        {
            burstBulletsLeft--;
            Invoke(nameof(FireWeapon), shootingDelay);
        }
    }

    private void Reload()
    {
        SoundManager.Instance?.PlayReloadSound(thisWeaponModel);
        animator?.SetTrigger("RELOAD");
        isReloading = true;
        Invoke(nameof(ReloadCompleted), reloadTime);
    }

    private void ReloadCompleted()
    {
        bulletsLeft = magazineSize;
        isReloading = false;
    }

    private void ResetShot()
    {
        readyToShoot = true;
        allowReset = true;
    }

    private Vector3 CalculateDirectionAndSpread()
    {
        Camera cam = Camera.main;
        if (cam == null)
            return bulletSpawn.forward;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out RaycastHit hit))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(100);

        Vector3 direction = targetPoint - bulletSpawn.position;

        float x = Random.Range(-spreadIntensity, spreadIntensity);
        float y = Random.Range(-spreadIntensity, spreadIntensity);

        return direction + new Vector3(x, y, 0);
    }

    private IEnumerator DestroyBulletAfterTime(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bullet != null)
            Destroy(bullet);
    }
}

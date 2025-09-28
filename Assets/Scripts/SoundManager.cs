using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static Weapon;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; set; }

    public AudioSource ShootingChannel;

    public AudioClip P1911Shot;
    public AudioClip AK74Shot;

    public AudioSource reloadingSoundAK74;
    public AudioSource reloadingSound1911;

    public AudioSource emptyMagazineSound1911;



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

    public void PlayShootingSound (WeaponModel weapon)
    {         switch (weapon)
        {
            case WeaponModel.Pistol1911:
                ShootingChannel.PlayOneShot(P1911Shot);
                break;
            case WeaponModel.AK74:
                ShootingChannel.PlayOneShot(AK74Shot);
                break;
        }
    }

    public void PlayReloadSound(WeaponModel weapon)
    {
        switch (weapon)
        {
            case WeaponModel.Pistol1911:
                if (reloadingSound1911 != null)
                    reloadingSound1911.Play();
                break;
            case WeaponModel.AK74:
                if (reloadingSoundAK74 != null)
                    reloadingSoundAK74.Play();
                break;
        }
    }
}

using System.Security.Cryptography;
using UnityEngine;

public class Railgun : MonoBehaviour, IWeapon
{
    public string gunName;

    public float baseDmg;

    public float shootingCooldown;

    public float maxChargeTime;
    public AnimationCurve chargingDmgMult;

    public GameObject projectile;

    public Transform shootPoint;

    public GameObject weaponModel;

    bool canShoot = false;
    public bool chargable { get; set; } = true;

    float currentHoldDuration;
    float holdStartTime;

    bool charging;

    void Update()
    {
        if (charging)
        {
            currentHoldDuration = Time.time - holdStartTime;
        }
    }

    public void Hold()
    {
        currentHoldDuration = 0;
        charging = true;

        holdStartTime = Time.time;
    }

    public void Shoot(Vector3 exactPoint, GameObject aimObject = null)
    {
        if (!canShoot)
        {
            return;
        }
        charging = false;
        shootPoint.LookAt(exactPoint);
        GameObject instantiatedProjectile = Instantiate(projectile, shootPoint.position, shootPoint.rotation);
        Destroy(instantiatedProjectile, 5);
    }

    public void EnableWeapon()
    {
        canShoot = true;
        weaponModel.SetActive(true);
    }

    public void DisableWeapon()
    {
        charging = false;
        canShoot = false;
        weaponModel.SetActive(false);
    }
}

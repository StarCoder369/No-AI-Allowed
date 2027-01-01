using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;

[System.Serializable]
public class ChargeEffects
{
    public float chargeTime;
    public float dmgMult;
    public float speedMult;
    public float impactMult;
    public float projectileSizeMult;
}

public class Railgun : MonoBehaviour, IWeapon
{
    public string gunName;

    public float baseDmg;

    public float shootingCooldown;

    public float maxChargeTime;

    // So these are independent from the ChargeEffects.
    public AnimationCurve chargingDmgMult;
    public AnimationCurve chargingSpeedMult;
    public AnimationCurve chargingImpactMult;
    public AnimationCurve chargingSizeMult;

    public List<ChargeEffects> chargeEffects;

    public GameObject projectile;

    public Transform shootPoint;

    public GameObject weaponModel;

    bool canShoot = false;
    [field: SerializeField] public bool chargable { get; set; } = true;

    [field: SerializeField] public float crosshairImpulseAmount { get; set; } = 0.9f;
    [field: SerializeField] public float crosshairImpulseTimeIn { get; set; } = 0.05f;
    [field: SerializeField] public float crosshairImpulseTimeOut { get; set; } = 0.05f;

    [field: SerializeField] public Sprite crosshair { get; set; }

    float currentHoldDuration;
    float holdStartTime;

    bool charging;
    float subReleaseDmg;
    float subReleaseSpeed;
    float subReleaseImpact;
    float subReleaseSize;
    float curveReleaseDmg;
    float curveReleaseSpeed;
    float curveReleaseImpact;
    float curveReleaseSize;
    float releaseDmg;
    float releaseSpeed;
    float releaseImpact;
    float releaseSize;
    int chargeEffectIndex = 0;

    void Update()
    {
        if (charging)
        {
            currentHoldDuration = Time.time - holdStartTime;
            CalculateChargeEffects();
            CalculateChargeCurves();
        }
    }

    public void CalculateChargeEffects()
    {
        if (currentHoldDuration >= chargeEffects[chargeEffectIndex].chargeTime)
        {
            subReleaseDmg = chargeEffects[chargeEffectIndex].dmgMult;
            subReleaseImpact = chargeEffects[chargeEffectIndex].impactMult;
            subReleaseSize = chargeEffects[chargeEffectIndex].projectileSizeMult;
            subReleaseSpeed = chargeEffects[chargeEffectIndex].speedMult;
            chargeEffectIndex++;
        }
    }

    public void CalculateChargeCurves()
    {
        if (currentHoldDuration <= maxChargeTime)
        {
            curveReleaseDmg = chargingDmgMult.Evaluate(currentHoldDuration / maxChargeTime);
            curveReleaseSpeed = chargingSpeedMult.Evaluate(currentHoldDuration / maxChargeTime);
            curveReleaseImpact = chargingImpactMult.Evaluate(currentHoldDuration / maxChargeTime);
            curveReleaseSize = chargingSizeMult.Evaluate(currentHoldDuration / maxChargeTime);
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
        CrosshairManager.Instance.CrosshairImpulse(crosshairImpulseAmount, crosshairImpulseTimeIn, crosshairImpulseTimeOut);
    }

    public void EnableWeapon()
    {
        if (crosshair != null)
        {
            CrosshairManager.Instance.SetCrosshair(crosshair);
        }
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

using UnityEngine;

public class Railgun : MonoBehaviour
{
    public string gunName;

    public float baseDmg;

    public float shootingCooldown;

    public float maxChargeTime;
    public AnimationCurve chargingDmgMult;

    public GameObject projectile;

    public Transform shootPoint;

    void Update()
    {

    }

    public void Shoot()
    {
        GameObject instantiatedProjectile = Instantiate(projectile, shootPoint.position, shootPoint.rotation);
    }
}

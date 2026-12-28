using UnityEngine;

public interface IWeapon
{
    void Shoot(Vector3 exactPoint, GameObject aimObject = null);
    void Hold();
    void DisableWeapon();
    void EnableWeapon();

    bool chargable { get; }
}

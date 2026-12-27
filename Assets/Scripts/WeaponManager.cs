using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponManager : MonoBehaviour
{
    public List<GameObject> weapons;

    public int weaponIndex = 0;

    // Should make it so whenever current weapon is called, it returns the current weapon... maybe?
    public GameObject currentWeapon
    {
        get
        {
            return weapons[weaponIndex];
        }
    }

    public InputActionReference[] weaponInputs;

    void OnEnable()
    {
        foreach (InputActionReference inputAction in weaponInputs)
        {
            inputAction.action.Enable();

        }
    }

    void OnDisable()
    {
        foreach (InputActionReference inputAction in weaponInputs)
        {
            inputAction.action.Disable();

        }
    }
}

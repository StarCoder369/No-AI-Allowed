using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponManager : MonoBehaviour
{
    public List<GameObject> weaponObjects;
    public List<IWeapon> weapons = new();

    public int weaponIndex = 0;

    // Actions basically hold functions
    Action<InputAction.CallbackContext>[] callbackContexts;

    // Should make it so whenever current weapon is called, it returns the current weapon... maybe?
    public IWeapon currentWeapon
    {
        get
        {
            return weapons[weaponIndex];
        }
    }

    public InputActionReference[] weaponInputs;
    public InputActionReference shootInput;

    public Camera mainCam;

    public float maxAimDistance = 100;

    // Doing this in case player shouldn't be able to aim at something like water or something.
    public LayerMask aimableMask;

    public GameObject aimingObject;

    // This is the exact point the player is aiming at.
    public Vector3 exactAimPoint;

    bool isPressed = false;
    float currentHoldDuration;
    float holdStartTime;

    void Awake()
    {
        callbackContexts = new Action<InputAction.CallbackContext>[weaponInputs.Length];

        foreach (GameObject obj in weaponObjects)
        {
            if (obj != null && obj.TryGetComponent<IWeapon>(out var weapon))
            {
                weapons.Add(weapon);
            }
        }

        for (int i = 0; i < weaponInputs.Length; i++)
        {
            int slotIndex = i;
            // Basically stores the function with the correct index inside the array
            callbackContexts[i] = ctx => EquipWeapon(slotIndex);
        }
    }

    void Start()
    {
        mainCam = Camera.main;
        currentWeapon.EnableWeapon();
    }

    void OnEnable()
    {
        for (int i = 0; i < weaponInputs.Length; i++)
        {
            weaponInputs[i].action.Enable();

            // Whenever the action is performed, it should run the saved function inside callback contexts
            weaponInputs[i].action.performed += callbackContexts[i];
        }

        shootInput.action.Enable();

        shootInput.action.started += OnHold;
        shootInput.action.canceled += OnRelease;
    }

    void OnDisable()
    {
        for (int i = 0; i < weaponInputs.Length; i++)
        {
            weaponInputs[i].action.performed -= callbackContexts[i];
            weaponInputs[i].action.Disable();
        }
        shootInput.action.Disable();
        shootInput.action.started -= OnHold;
        shootInput.action.canceled -= OnRelease;
    }

    void Update()
    {
        Ray ray = mainCam.ViewportPointToRay(new(0.5f, 0.5f, 0));

        if (Physics.Raycast(ray, out RaycastHit hit, maxAimDistance, aimableMask))
        {
            aimingObject = hit.transform.gameObject;
            exactAimPoint = hit.point;
        }
        else
        {
            aimingObject = null;
            exactAimPoint = ray.GetPoint(100);
        }

        if (isPressed)
        {
            currentHoldDuration = Time.time - holdStartTime;
        }
    }

    public void EquipWeapon(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= weapons.Count)
        {
            return;
        }

        currentWeapon.DisableWeapon();

        weaponIndex = slotIndex;

        currentWeapon.EnableWeapon();
    }

    public void OnHold(InputAction.CallbackContext context)
    {
        if (currentWeapon.chargable)
        {
            isPressed = true;
            currentHoldDuration = 0;
            holdStartTime = Time.time;
        }
        else
        {
            currentWeapon.Shoot(exactAimPoint);
        }
    }

    public void OnRelease(InputAction.CallbackContext context)
    {
        if (!isPressed || !currentWeapon.chargable) return;
        isPressed = false;
        currentHoldDuration = 0f;
        currentWeapon.Shoot(exactAimPoint);
    }
}

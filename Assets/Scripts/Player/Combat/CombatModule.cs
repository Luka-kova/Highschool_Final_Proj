using UnityEngine;
using UnityEngine.InputSystem;

public class CombatModule : MonoBehaviour
{
    [SerializeField] PlayerData playerData;

    [Header("Equipped Weapon")]
    [SerializeField] private WeaponBase currentWeapon;

    private void Start()
    {
        EquipWeapon();
    }

    private void Update()
    {
        transform.localScale = new Vector3(playerData.direction, 1f, 1f);
    }

    // Switches selected slot and calls item switch
    public void SwitchSlot(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (int.TryParse(context.control.name, out int slot))
            {
                playerData.selectedSlot = slot-1;
                EquipWeapon(slot-1);
            }
        }
    }

    //Overloaded functions for switching/equiping weapons

    public void EquipWeapon(WeaponBase weapon)
    {
        currentWeapon = weapon;
    }

    public void EquipWeapon(int slot)
    {
        try
        {
            currentWeapon = playerData.equippedWeapons[slot];
            Debug.Log(slot + " : " + (playerData.equippedWeapons[slot].WeaponName != null ? playerData.equippedWeapons[slot].WeaponName : "is eampty"));
        }
        catch { }
    }

    public void EquipWeapon()
    { 
        currentWeapon = playerData.equippedWeapons[playerData.selectedSlot];
    }

    // Calls light attack on held weapon
    public void OnLightAttack(InputAction.CallbackContext context)
    {
        if (currentWeapon != null && context.performed)
        {
            currentWeapon.LightAttack();
        }
        else
        {
            Debug.Log("No weapon equipped!");
        }
    }
}

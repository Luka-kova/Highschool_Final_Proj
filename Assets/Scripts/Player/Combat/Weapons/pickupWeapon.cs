using UnityEngine;
using UnityEngine.InputSystem;

public class pickupWeapon : MonoBehaviour
{
    [SerializeField] WeaponBase weaponData;
    [SerializeField] GameObject weaponIData;
    [SerializeField] PlayerData playerData;
    [SerializeField] Transform weaponHolderI;
    [SerializeField] GameObject weaponHolderGO;
    private Collider2D coll;

    public WeaponBase[] weaponList;

    private void Start()
    {
        playerData = GetComponentInParent<PlayerData>();
    }
    public void PickupWeapon(InputAction.CallbackContext context)
    {
        if (weaponIData != null && context.performed)
        {
            if (playerData.equippedWeapons[0] == null)
            {
                Instantiate(weaponIData, weaponHolderI);
                Destroy(coll.gameObject);


                weaponList = weaponHolderGO.GetComponentsInChildren<WeaponBase>();
                weaponData = weaponList[0];
                weaponHolderGO.GetComponent<CombatModule>().EquipWeapon(weaponData);


                playerData.equippedWeapons[0] = weaponData;
            }
            else if (playerData.equippedWeapons[1] == null)
            {
                Instantiate(weaponIData, weaponHolderI);
                Destroy(coll.gameObject);


                weaponList = weaponHolderGO.GetComponentsInChildren<WeaponBase>();
                weaponData = weaponList[1];


                playerData.equippedWeapons[1] = weaponData;
            }
            else
            {
                Instantiate(playerData.equippedWeapons[playerData.selectedSlot].weaponItemPrefab, weaponHolderI.position, Quaternion.identity);
                Destroy(playerData.equippedWeapons[playerData.selectedSlot].gameObject);

                GameObject newWeaponGO = Instantiate(weaponIData, weaponHolderI);
                Destroy(coll.gameObject);

                WeaponBase newWeapon = newWeaponGO.GetComponent<WeaponBase>();

                playerData.equippedWeapons[playerData.selectedSlot] = newWeapon;
                weaponHolderGO.GetComponent<CombatModule>().EquipWeapon();
            }
            playerData.UpdateWeaponInSO();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        try
        {
            weaponIData = collision.GetComponent<tempScript>().item;
            coll = collision;
        }
        catch
        {
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
            weaponIData = null;
    }
}

using UnityEngine;

[CreateAssetMenu(fileName = "WeaponDatabase", menuName = "ScriptableObjects/WeaponDatabase")]
public class WeaponDatabase : ScriptableObject
{
    public WeaponBase[] allAvailableWeapons;

    public WeaponBase GetWeaponByID(string id)
    {
        foreach (var weapon in allAvailableWeapons)
        {
            if (weapon.WeaponID == id) return weapon;
        }
        return null;
    }
}
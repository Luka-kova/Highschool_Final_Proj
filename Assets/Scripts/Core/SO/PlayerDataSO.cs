using System.Collections.Generic;
using UnityEngine;
using System;


[CreateAssetMenu(fileName = "PlayerData", menuName = "ScriptableObjects/PlayerData")]
public class PlayerDataSO : ScriptableObject
{
    public event Action weaponInventoryChange;
    public event Action itemInventoryChange;


    public float BaseMaxHealth { get; private set; } = 100;
    public float maxHealth = 100;
    public float health = 100;
    public int coins = 0;
    public string[] weaponIDs = new string[] { "", "" };
    public int[] itemIDs = new int[9];
    public bool isDead = false;
    public List<int> lvlOrder = new List<int>();
    public int currentLvlID = 0;

    public float additionalDamage = 0;
    public float additionalDamagePerc = 1;
    public float defence = 0;

    public string healthText = "100/100";
    public int selectedSlot = 0;
    public Sprite weaponSprite = null;
    public Sprite offhandWeaponSprite = null;
    public Sprite selectedItemSprite = null;
    public Vector2 playerPosition = new Vector2();

    private void OnEnable()
    {
        maxHealth = 100;
        health = 100;
        coins = 0;
        weaponIDs = new string[] { "", "" };
        itemIDs = new int[9];
        isDead = false;
        lvlOrder = new List<int>();
        currentLvlID = 0;
        additionalDamage = 0;
        additionalDamagePerc = 1;
        defence = 0;
        healthText = "100/100";
        selectedSlot = 0;
        weaponSprite = null;
        offhandWeaponSprite = null;
        selectedItemSprite = null;
        playerPosition = new Vector2();
        SaveSystem.LoadPlayerData(this);
    }

    public void UpdateWeaponInventory() => weaponInventoryChange?.Invoke();
    public void RaiseWeaponChange() => weaponInventoryChange?.Invoke();

    public void UpdateItemInventory() => itemInventoryChange?.Invoke();
    public void RaiseInvChange() => itemInventoryChange?.Invoke();
}

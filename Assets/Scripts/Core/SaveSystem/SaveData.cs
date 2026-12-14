using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SaveData
{
    public float maxHealth = 100;
    public float health = 100;
    public int coins = 0;
    public string[] weaponIDs = new string[] { "", "" };
    public int selectedSlot = 0;
    public int[] itemIDs = new int[9];
    public bool isDead = false;
    public List<int> lvlOrder = new List<int>();
    public int currentLvlID = 0;
    public float defence = 0;
    public float additionalDamage = 0;
    public float additionalDamagePerc = 1;

    public SaveData(PlayerDataSO data)
    {
        maxHealth = data.maxHealth;
        health = data.health;
        coins = data.coins;
        weaponIDs = data.weaponIDs;
        selectedSlot = data.selectedSlot;
        itemIDs = data.itemIDs;
        isDead = data.isDead;
        lvlOrder = data.lvlOrder;
        currentLvlID = data.currentLvlID;
        defence = data.defence;
        additionalDamage = data.additionalDamage;
        additionalDamagePerc = data.additionalDamagePerc;
    }

    public SaveData() { }
}

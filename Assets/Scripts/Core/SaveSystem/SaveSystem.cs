using System;
using System.IO;
using UnityEngine;

public static class SaveSystem
{
    public static SaveData defaultSettings = new SaveData();

    public static string Path => System.IO.Path.Combine(Application.persistentDataPath , "monkey.banana");
    public static string TempPath => Path + ".temp";

    public static void SavePlayerData(SaveData data)
    {
        string json = JsonUtility.ToJson(data);
        string encryptedJson = EncryptionTool.Encrypt(json);

        File.WriteAllText(TempPath, encryptedJson);

        if (File.Exists(Path)) File.Replace(TempPath, Path, null);
        else File.Move(TempPath, Path);
    }

    public static SaveData GetPlayerData(int iteration = 0)
    {
        try
        {
            string encryptedJson = File.ReadAllText(Path);
            string json = EncryptionTool.Decrypt(encryptedJson);

            SaveData data = JsonUtility.FromJson<SaveData>(json);
            return data;
        }
        catch
        {
            ResetData(true);
            return defaultSettings;
        }
    }

    public static void ResetData(bool fullDefaults = false)
    {
        if (!fullDefaults)
        {
            try
            {
                defaultSettings.coins = GetPlayerData().coins;
            }
            catch (Exception e)
            {
                Debug.LogError(e);
            }
        }

        SavePlayerData(defaultSettings);
    }

    public static void LoadPlayerData(PlayerDataSO playerData)
    {
        SaveData saveData = GetPlayerData();
        playerData.maxHealth = saveData.maxHealth;
        playerData.health = saveData.health;
        playerData.coins = saveData.coins;
        playerData.weaponIDs = saveData.weaponIDs;
        playerData.selectedSlot = saveData.selectedSlot;
        playerData.itemIDs = saveData.itemIDs;
        playerData.isDead = saveData.isDead;
        playerData.lvlOrder = saveData.lvlOrder;
        playerData.currentLvlID = saveData.currentLvlID;
        playerData.defence = saveData.defence;
        playerData.additionalDamage = saveData.additionalDamage;
        playerData.additionalDamagePerc = saveData.additionalDamagePerc;
    }
}

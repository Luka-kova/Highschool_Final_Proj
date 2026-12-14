
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerData : MonoBehaviour, IDamageable, IHealable
{
    public Coroutine eyeFrames;

    [Header("References")]
    [SerializeField] WeaponDatabase db;
    [SerializeField] PlayerDeathEvent playerDeathEvent;
    [SerializeField] PlayerDataSO data;
    [SerializeField] ItemsDataBase itemsDB;
    public Animator anim;
    [SerializeField] Door doorsInRange;

    [Header("Equiped weapons")]
    public WeaponBase[] equippedWeapons;
    public int selectedSlot = 0;

    [Header("Equiped Items")]
    public int[] itemIDs = new int[9];

    [Header("Player properties")]
    public int direction;

    private void Awake()
    {
        CombatModule combatMod = GetComponentInChildren<CombatModule>();
        SaveSystem.SavePlayerData(new SaveData(data));
        LoadWeaponsFromSO();
        try { equippedWeapons[0] = Instantiate(equippedWeapons[0], transform.position, Quaternion.identity, combatMod.transform); } catch { }
        try { equippedWeapons[1] = Instantiate(equippedWeapons[1], transform.position, Quaternion.identity, combatMod.transform); } catch { }
        UpdateWeaponInSO();
        LoadItemsFromSO();
        data.itemInventoryChange += UpdatePlayerStats;
    }

    private void Start()
    {
        if (data.lvlOrder.Count == 0)
        {
            List<int> lvlIDs = new List<int>();
            foreach (var level in lvlDB.allLevels)
            {
                if (level.id >= 0) lvlIDs.Add(level.id);
            }

            for (int i = 0; i < lvlIDs.Count; i++)
            {
                int j = UnityEngine.Random.Range(0, lvlIDs.Count);
                (lvlIDs[i], lvlIDs[j]) = (lvlIDs[j], lvlIDs[i]);
            }

            lvlIDs = lvlIDs.Take(lvlIDs.Count >= 5 ? 5 : lvlIDs.Count).ToList();

            lvlIDs.Insert(0, -1);

            data.lvlOrder = lvlIDs;
        }
    }

    private void LoadItemsFromSO()
    {
        itemIDs = data.itemIDs;
        UpdatePlayerStats();
    }

    private void LoadWeaponsFromSO()
    {
        if (data.weaponIDs == null) return;

        equippedWeapons = new WeaponBase[data.weaponIDs.Length];
        for (int i = 0; i < data.weaponIDs.Length; i++)
        {
            equippedWeapons[i] = db.GetWeaponByID(data.weaponIDs[i]);
        }

        selectedSlot = data.selectedSlot;
    }

    public void UpdateWeaponInSO()
    {
        for (int i = 0; i < data.weaponIDs.Length; i++)
        {
            if (equippedWeapons[i] != null) data.weaponIDs[i] = equippedWeapons[i].WeaponID;
        }
    }

    private void Die()
    {
        data.isDead = true;
        ((IPlayerDeathRaiser)playerDeathEvent).RaiseDeath();
    }

    void IDamageable.ApplyDamage(IDamageable.Damage incommingDamage)
    {
        if (data.isDead) return;

        if (eyeFrames != null) return;

        if (incommingDamage.faction == IDamageable.Faction.Player) return;

        Debug.Assert(incommingDamage.amount >= 0f, "Damage must be non-negative");

        data.health = Mathf.Clamp(data.health - incommingDamage.amount * (1-data.defence), 0f, data.maxHealth);

        eyeFrames = incommingDamage.faction != IDamageable.Faction.Boss ? StartCoroutine(EyeFrames(0.1f)) : StartCoroutine(EyeFrames(1f));

        if(data.health <= 0f)
        {
            Die();
            SaveSystem.ResetData();
            SceneManager.LoadScene("MainMenu");
        }
    }

    void IHealable.ApplyHeal(IHealable.Heal incommingHeal)
    {
        if (data.isDead) return;

        Debug.Assert(incommingHeal.amount >= 0f, "Heal must be non-negative");

        data.health = Mathf.Clamp(data.health + incommingHeal.amount, 0f, data.maxHealth);
    }

    void Update()
    {
        data.weaponSprite = equippedWeapons[selectedSlot] != null ? equippedWeapons[selectedSlot].WeaponIcon : null;
        data.offhandWeaponSprite = equippedWeapons[Mathf.Abs(selectedSlot-1)] != null ? equippedWeapons[Mathf.Abs(selectedSlot - 1)].WeaponIcon : null;
        data.healthText = Mathf.Ceil(data.health) + "/" + Mathf.Ceil(data.maxHealth);
        data.selectedSlot = selectedSlot;
        data.playerPosition = new Vector2(transform.position.x, transform.position.y);
    }

    public void UpdatePlayerStats()
    {
        float startDef = data.defence;
        float startDamage = data.additionalDamage;
        float startHealth = data.health;
        float startMaxHealth = data.maxHealth;

        float startMaxHealthPerc = data.maxHealth / data.BaseMaxHealth;
        float startHealthPerc = startHealth / startMaxHealth;

        float fullHealthBoost = 0;
        float fullDef = 0;
        float fullDamage = 0;
        float fullHealthBoostPerc = 0;
        float fullDefPerc = 0;
        float fullDamagePerc = 0;

        foreach (int itemID in itemIDs)
        {
            ItemSO item = itemsDB.GetItemById(itemID);
            if (item == null) continue;
            fullHealthBoost += item.healthBuff;
            fullDef += item.damageReduction;
            fullDamage += item.damageBuff;
            fullHealthBoostPerc += item.healPercBuff;
            fullDamagePerc += item.damagePercBuff;
            fullDefPerc += item.damagePercReduction;
        }

        data.maxHealth = (data.BaseMaxHealth + fullHealthBoost) * (1 + fullHealthBoostPerc / 100);
        data.health = data.maxHealth * startHealthPerc;
        data.defence = Mathf.Min(fullDefPerc / 100, 0.9f);
        data.additionalDamage = fullDamage;
        data.additionalDamagePerc = Mathf.Max(fullDamagePerc / 100 + 1, 0.1f);
    }


    [SerializeField] LevelDatabase lvlDB;

    public void ChangeLevel(InputAction.CallbackContext context)
    {
        if (!context.performed || doorsInRange == null) return;

        if (data.lvlOrder.Count > 0 && data.lvlOrder[data.lvlOrder.Count - 1] != -1)
        {
            int lvlID = data.lvlOrder[data.lvlOrder.Count - 1];
            data.lvlOrder.RemoveAt(data.lvlOrder.Count - 1);
            data.currentLvlID = lvlID;
            SaveSystem.SavePlayerData(new SaveData(data));
            SceneManager.LoadScene(lvlDB.GetLevelById(lvlID));
        }
        else if (data.lvlOrder[data.lvlOrder.Count - 1] == -1)
        {
            SceneManager.LoadScene("BossLevel");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out Door door)) doorsInRange = door;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<Door>()) doorsInRange = null;
    }

    public IEnumerator EyeFrames(float time)
    {
        yield return new WaitForSeconds(time);
        eyeFrames = null;
    }
}

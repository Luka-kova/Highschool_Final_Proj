using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class ItemSO : ScriptableObject
{
    public Sprite itemSprite;
    public int id;
    public string name;
    public string description;
    public GameObject onGroundPrefab;

    public float healthBuff;
    public float healPercBuff = 1;
    public float damageBuff;
    public float damagePercBuff = 1;
    public float damageReduction;
    public float damagePercReduction = 1;
}

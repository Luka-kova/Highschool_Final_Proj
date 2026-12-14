using UnityEngine;

[CreateAssetMenu(fileName = "ItemsDataBase", menuName = "Scriptable Objects/ItemsDataBase")]
public class ItemsDataBase : ScriptableObject
{
    [System.Serializable]
    public struct Item
    {
        public ItemSO itemSO;
    }

    public Item[] allItems;

    public ItemSO GetItemById(int ID)
    {
        foreach (Item item in allItems)
        {
            if (item.itemSO.id == ID)
            {
                return item.itemSO;
            }
        }
        return null;
    }
}

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PickupItems : MonoBehaviour
{
    [SerializeField] PlayerData playerData;
    [SerializeField] PlayerDataSO playerDataSO;
    [SerializeField] ItemsDataBase itemsDB;

    [SerializeField] private int itemID;
    [SerializeField] private List<ItemReferencer> itemsInRange;
    [SerializeField] private Collider2D coll;
    [SerializeField] private int selectedIndex = 0;
    [SerializeField] private Chest chestinRange;

    public void PickupItem(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if(chestinRange != null)
        {
            chestinRange.OpenChest();
            return;
        }

        if (itemsInRange.Count < 1) return;

        for (int i = 0; i < playerData.itemIDs.Length; i++)
        {
            if (playerData.itemIDs[i] == 0)
            {
                if (selectedIndex >= itemsInRange.Count) selectedIndex = itemsInRange.Count - 1;
                playerData.itemIDs[i] = itemsInRange[selectedIndex].itemSO.id;
                Destroy(itemsInRange[selectedIndex].gameObject);
                playerData.UpdatePlayerStats();
                break;
            }
        }

        SwapItem();
    }

    public void SwapItem()
    {
        playerData.UpdatePlayerStats();
        Debug.Log("Item inventory full!");
        //make swap logic
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out ItemReferencer item)) 
        {
            try
                {itemsInRange.Add(item);
                UpdateSelectIndex();
                UpdateSelectedSprite();
                coll = collision;
            }
            catch { }
        }

        if (collision.TryGetComponent(out Chest chest))
        {
            try
            {
                chestinRange = chest;
                UpdateSelectedSprite();
            }
            catch { }
        }
     }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out ItemReferencer item))
        {
            try
            {
                itemsInRange.Remove(item);
                UpdateSelectIndex();
                UpdateSelectedSprite();
            }
            catch { }
        }

        if (collision.TryGetComponent(out Chest chest))
        {
            try
            {
                chestinRange = null;
                UpdateSelectedSprite();
            }
            catch { }
        }
    }

    public void CycleThroughItems(int a)
    {
        int direction = a;
        selectedIndex += direction;
        if (selectedIndex < 0) selectedIndex = itemsInRange.Count-1;
        if (selectedIndex >= itemsInRange.Count) selectedIndex = 0;
        UpdateSelectIndex();

        UpdateSelectedSprite();
    }

    private void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.qKey.isPressed && !keyboard.eKey.wasPressedThisFrame)
        {
            CycleThroughItems(-1);
        }
        else if (!keyboard.qKey.isPressed && keyboard.eKey.wasPressedThisFrame)
        {
            CycleThroughItems(1);
        }
    }

    private void UpdateSelectIndex()
    {
        if (selectedIndex >= itemsInRange.Count) selectedIndex = itemsInRange.Count - 1;
        if (selectedIndex == -1) selectedIndex = 0;
    }

    private void UpdateSelectedSprite()
    {
        if(chestinRange != null)
        {
            try
            {
                Sprite sprite = chestinRange.gameObject.GetComponent<SpriteRenderer>().sprite;
                playerDataSO.selectedItemSprite = sprite;
            }
            catch 
            {
                playerDataSO.selectedItemSprite = null;
            }
            return;
        }

        UpdateSelectIndex();
        try
        {
            Sprite sprite = itemsInRange[selectedIndex].itemSO.itemSprite;
            playerDataSO.selectedItemSprite = sprite;
        }
        catch 
        {
            playerDataSO.selectedItemSprite = null;
        }
    }
}

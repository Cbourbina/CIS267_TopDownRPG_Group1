using UnityEngine;
[System.Serializable]
public class InventorySlot
{
    public ItemData itemData;
    public int stackAmount;
    public int currentDurability;

    //Puts item and amount of that item into inventory slot
    public void setInventorySlot(ItemData item)
    {
        itemData = item;
        stackAmount = 1;
        if (item is WeaponData weapon)
        {
            currentDurability = weapon.maxDurability;
        }
    }

    //Clears inventory slot so that it is empty
    public void clearInventorySlot()
    {
        itemData = null;
        stackAmount = 0;
    }

    public bool IsEmpty => itemData == null || stackAmount <= 0;
}

using UnityEngine;
[System.Serializable]
public class InventorySlot
{
    public ItemData itemData;
    public int stackAmount;

    //Puts item and amount of that item into inventory slot
    public void setInventorySlot(ItemData item)
    {
        itemData = item;
        stackAmount = 1;
    }

    //Clears inventory slot so that it is empty
    public void clearInventorySlot()
    {
        itemData = null;
        stackAmount = 0;
    }
}

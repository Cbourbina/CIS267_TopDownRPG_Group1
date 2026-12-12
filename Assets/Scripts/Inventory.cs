using System;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField]
    private Transform hand;
    [SerializeField]
    private InventorySlot[] inventorySlots = new InventorySlot[5];

    private int slotIndex = 0;
    private GameObject equipped;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectSlot(slotIndex);
    }

    // Update is called once per frame
    void Update()
    {
        handleInput();
    }

    public void selectSlot(int slotNum)
    {
        //Destroys current weapon/item
        if (equipped)
        {
            Destroy(equipped);
        }
        //Grabs weapon/item from selected inventory slot
        InventorySlot newItem = inventorySlots[slotNum];
        if (newItem.itemData != null)
        {
            //Spawns newly selected weapon/item in players hand if it exists
            equipped = Instantiate(newItem.itemData.prefab, hand);
            Debug.Log(newItem.itemData.itemName + " has been equipped from inventory slot " + slotNum);
        }
    }

    public void addItem(ItemData newItem)
    {
        //If item is stackable look for already existing item and add to its amount
        if (newItem.canStack)
        {
            for (int i = 0; i < inventorySlots.Length; i++)
            {
                if (inventorySlots[i].itemData != null && inventorySlots[i].itemData == newItem)
                {
                    inventorySlots[i].stackAmount += 1;
                }
            }
        }
        else
        {
            //Find first open inventory slot and put item there
            for (int i = 0; i < inventorySlots.Length; i++)
            {
                if (inventorySlots[i].itemData == null)
                {
                    inventorySlots[i].setInventorySlot(newItem);
                    //Equip item if it is put into currently selected slot
                    if (i == slotIndex)
                    {
                        selectSlot(i);
                    }
                    return;
                }
            }
        }
    }

    private void handleInput()
    {
        bool inputDetected = false;
        //Keyboard input
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectSlot(0);
            slotIndex = 0;
            inputDetected = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectSlot(1);
            slotIndex = 1;
            inputDetected = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectSlot(2);
            slotIndex = 2;
            inputDetected = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            selectSlot(3);
            slotIndex = 3;
            inputDetected = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            selectSlot(4);
            slotIndex = 4;
            inputDetected = true;
        }
        //Scroll wheel input
        else
        {
            float scrollValue = Input.GetAxis("Mouse ScrollWheel");
            if (scrollValue > 0f)
            {
                slotIndex -= 1;
                if (slotIndex < 0)
                {
                    slotIndex = 4;
                }
                inputDetected = true;
            }
            else if (scrollValue < 0f)
            {
                slotIndex += 1;
                if (slotIndex > 4)
                {
                    slotIndex = 0;
                }
                inputDetected = true;
            }
        }
        if (inputDetected)
        {
            selectSlot(slotIndex);
            Debug.Log(slotIndex);
        }
    }
}

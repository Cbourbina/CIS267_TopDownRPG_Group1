using UnityEngine;

public class HotbarUI : MonoBehaviour
{
    [SerializeField]
    private Inventory hotbar;
    [SerializeField]
    private HotbarSlotUI[] slots;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (hotbar != null)
        {
            hotbar.onChange += refreshUI;
            refreshUI();
        }
    }

    private void OnDestroy()
    {
        hotbar.onChange -= refreshUI;
    }

    public void refreshUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            bool isSelected;
            if (i == hotbar.SlotIndex)
            {
                isSelected = true;
            }
            else
            {
                isSelected= false;
            }
            slots[i].updateSlot(hotbar.Slots[i], isSelected);
        }
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HotbarSlotUI : MonoBehaviour
{
    [SerializeField]
    private Image backgroundImage;
    [SerializeField]
    private Image icon;
    [SerializeField]
    private TextMeshProUGUI infoText;

    //Set colors to tell which slot is selected
    [SerializeField]
    private Color normal = new Color(0.2f, 0.2f, 0.2f, 0.85f);
    [SerializeField]
    private Color selected = new Color(0.95f, 0.75f, 0.2f, 1f);

    public void updateSlot(InventorySlot slot, bool isSelected)
    {
        if (isSelected == true)
        {
            backgroundImage.color = selected;
        }
        else
        {
            backgroundImage.color = normal;
        }

        if (slot == null || slot.IsEmpty || slot.itemData == null)
        {
            icon.enabled = false;
            infoText.text = "";
            return;
        }

        icon.enabled = true;
        icon.sprite = slot.itemData.icon;

        //Show durability or item count
        if (slot.itemData is WeaponData weapon && weapon.maxDurability > 0)
        {
            infoText.text = slot.currentDurability + "/" + weapon.maxDurability;
        }
        else if (slot.stackAmount > 1)
        {
            infoText.text = slot.stackAmount.ToString();
        }
        else
        {
            infoText.text = "";
        }
    }
}

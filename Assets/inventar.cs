using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    public Image[] slots = new Image[4];  // drag Slot1–Slot4 here in Inspector

    // Add an item (icon) to the first empty slot
    public bool AddItem(Sprite icon)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].sprite == null) // empty slot
            {
                slots[i].sprite = icon;
                slots[i].color = Color.white; // make sure visible
                return true;
            }
        }

        Debug.Log("Inventory full!");
        return false;
    }

    // Remove item from a specific slot
    public void ClearSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
        {
            slots[slotIndex].sprite = null;
            slots[slotIndex].color = new Color(1, 1, 1, 0); // make transparent
        }
    }

    // Use item in a slot
    public Sprite UseItem(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
        {
            Sprite used = slots[slotIndex].sprite;
            if (used != null)
            {
                ClearSlot(slotIndex);
                return used;
            }
        }
        return null;
    }
}

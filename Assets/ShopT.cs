using UnityEngine;
using UnityEngine.UI;

public class Inventory : MonoBehaviour
{
    public Image[] slots = new Image[4]; // 4 slots

    // Add an item to a slot (icon sprite)
    public void AddItem(Sprite icon, int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
        {
            slots[slotIndex].sprite = icon;
            slots[slotIndex].color = Color.white; // make sure it's visible
        }
    }

    // Clear a slot
    public void ClearSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < slots.Length)
        {
            slots[slotIndex].sprite = null;
            slots[slotIndex].color = new Color(1, 1, 1, 0); // invisible
        }
    }
}
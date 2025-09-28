using UnityEngine;
using UnityEngine.UI;

public class ShopM : MonoBehaviour
{
    [Header("UI")]
    public GameObject shopPanel;   // drag the shop UI panel here
    public Text messageText;       // optional message text for feedback

    [Header("Player")]
    public PlayerMoney playerMoney; // drag your player (with PlayerMoney script) here
    public InventoryUI inventory;   // drag your InventoryUI here

    [System.Serializable]
    public class ShopItem
    {
        public string name;
        public Sprite icon;
        public int cost;
    }

    [Header("Shop Items")]
    public ShopItem[] items = new ShopItem[8]; // 8 shop items

    private bool isOpen = false;

    void Start()
    {
        // make sure the shop is closed at start
        if (shopPanel != null)
            shopPanel.SetActive(false);

        if (messageText != null)
            messageText.text = "";
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
            ToggleShop();
    }

    public void ToggleShop()
    {
        if (shopPanel == null) return;

        isOpen = !isOpen;
        shopPanel.SetActive(isOpen);

        if (messageText != null)
            messageText.text = isOpen ? "Welcome to the shop!" : "";
    }

    public void BuyItem(int index)
    {
        if (playerMoney == null || inventory == null) return;
        if (index < 0 || index >= items.Length) return;

        ShopItem item = items[index];

        if (playerMoney.money >= item.cost)
        {
            bool added = inventory.AddItem(item.icon);
            if (added)
            {
                playerMoney.SpendMoney(item.cost); // use your PlayerMoney method
                if (messageText != null)
                    messageText.text = "Bought " + item.name + " for " + item.cost + " coins!";
            }
            else
            {
                if (messageText != null)
                    messageText.text = "Inventory full!";
            }
        }
        else
        {
            if (messageText != null)
                messageText.text = "Not enough coins!";
        }
    }
}

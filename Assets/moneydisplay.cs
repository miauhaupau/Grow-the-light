using UnityEngine;
using UnityEngine.UI;

public class MoneyUI : MonoBehaviour
{
    public PlayerMoney playerMoney; // drag your Player object here
    public Text moneyText;          // drag your UI Text here

    void Update()
    {
        if (moneyText != null && playerMoney != null)
        {
            moneyText.text = "Coins: " + playerMoney.money;
        }
    }
}

using UnityEngine;
using TMPro;

public class PlayerMoney : MonoBehaviour
{
    public int money = 0;
    public TextMeshProUGUI moneyText; // tragi textul din Canvas aici

    void Start()
    {
        UpdateMoneyUI();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateMoneyUI();
    }

public void SpendMoney(int amount)
{
    money -= amount;
    UpdateMoneyUI();
}
    void UpdateMoneyUI()
    {
        if (moneyText != null)
            moneyText.text = "Coins: " + money;
    }
}
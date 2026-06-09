using UnityEngine;
using TMPro;

public class PlayerWallet : MonoBehaviour
{
    [Header("Money")]
    public int money = 0;

    [Header("UI")]
    public TextMeshProUGUI moneyText;

    private void Start()
    {
        UpdateMoneyUI();
    }

    public bool HasEnoughMoney(int amount)
    {
        return money >= amount;
    }

    public bool SpendMoney(int amount)
    {
        if (!HasEnoughMoney(amount))
        {
            Debug.Log("Not enough money.");
            return false;
        }

        money -= amount;
        UpdateMoneyUI();

        Debug.Log("Spent $" + amount + ". Current money: $" + money);
        return true;
    }

    public void AddMoney(int amount)
    {
        money += amount;
        UpdateMoneyUI();

        Debug.Log("Added $" + amount + ". Current money: $" + money);
    }

    public void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = money + "$";
        }
    }
}
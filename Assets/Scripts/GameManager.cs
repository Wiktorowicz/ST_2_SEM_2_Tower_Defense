
using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingMoney = 200;

    private int currentMoney;
    public int CurrentMoney => currentMoney;

    public event EventHandler<MoneyChangedEventArgs> MoneyChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        currentMoney = startingMoney;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0)
            return;

        currentMoney += amount;
        NotifyMoneyChanged();

        Debug.Log("Dodano " + amount + " pieniędzy. Aktualne saldo: " + currentMoney);
    }

    public bool TrySpendMoney(int amount)
    {
        if (amount <= 0 || currentMoney < amount)
            return false;

        currentMoney -= amount;
        NotifyMoneyChanged();

        Debug.Log("Wydano " + amount + ". Aktualne saldo: " + currentMoney);

        return true;
    }

    private void NotifyMoneyChanged()
    {
        MoneyChanged?.Invoke(this, new MoneyChangedEventArgs(currentMoney));
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}

public class MoneyChangedEventArgs : EventArgs
{
    public int CurrentMoney { get; }

    public MoneyChangedEventArgs(int currentMoney)
    {
        CurrentMoney = currentMoney;
    }
}

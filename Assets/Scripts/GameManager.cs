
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

        MoneyChanged?.Invoke(this, new MoneyChangedEventArgs(currentMoney));

        Debug.Log("Dodano " + amount + " pieniêdzy. Aktualne saldo: " + currentMoney);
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
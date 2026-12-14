
using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingMoney = 200;
    [SerializeField] private int startingBaseHealth = 50;

    private int currentMoney;
    private int currentBaseHealth;

    public int CurrentMoney => currentMoney;
    public int CurrentBaseHealth => currentBaseHealth;
    public bool IsGameOver { get; private set; }

    public event EventHandler<MoneyChangedEventArgs> MoneyChanged;
    public event EventHandler<BaseHealthChangedEventArgs> BaseHealthChanged;
    public event EventHandler GameOverEvent;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        currentMoney = startingMoney;
        currentBaseHealth = startingBaseHealth;
    }

    public void AddMoney(int amount)
    {
        if (amount <= 0 || IsGameOver)
            return;

        currentMoney += amount;
        NotifyMoneyChanged();

        Debug.Log("Dodano " + amount + " pieniędzy. Aktualne saldo: " + currentMoney);
    }

    public bool TrySpendMoney(int amount)
    {
        if (amount <= 0 || currentMoney < amount || IsGameOver)
            return false;

        currentMoney -= amount;
        NotifyMoneyChanged();

        Debug.Log("Wydano " + amount + ". Aktualne saldo: " + currentMoney);

        return true;
    }

    public void TakeBaseDamage(int damage)
    {
        if (damage <= 0 || IsGameOver)
            return;

        currentBaseHealth -= damage;
        currentBaseHealth = Mathf.Max(currentBaseHealth, 0);

        BaseHealthChanged?.Invoke(this, new BaseHealthChangedEventArgs(currentBaseHealth));

        Debug.Log("Baza otrzymała " + damage + " obrażeń. Pozostałe HP: " + currentBaseHealth);

        if (currentBaseHealth <= 0)
            GameOver();
    }

    private void GameOver()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        Debug.Log("GAME OVER! Baza została zniszczona!");

        GameOverEvent?.Invoke(this, EventArgs.Empty);

        Time.timeScale = 0f;
    }

    private void NotifyMoneyChanged()
    {
        MoneyChanged?.Invoke(this, new MoneyChangedEventArgs(currentMoney));
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Time.timeScale = 1f;
            Instance = null;
        }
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

public class BaseHealthChangedEventArgs : EventArgs
{
    public int CurrentHealth { get; }

    public BaseHealthChangedEventArgs(int currentHealth)
    {
        CurrentHealth = currentHealth;
    }
}

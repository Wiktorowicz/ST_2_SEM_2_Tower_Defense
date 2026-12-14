using System;
using UnityEngine;

public enum GameState {
    Playing,
    Paused,
    GameOver,
    Victory
}

public class GameManager : MonoBehaviour {
    public static GameManager Instance { get; private set; }

    [SerializeField] private int startingMoney = 200;
    [SerializeField] private int startingBaseHealth = 50;

    private int currentMoney;
    private int currentBaseHealth;

    public int CurrentMoney => currentMoney;
    public int CurrentBaseHealth => currentBaseHealth;
    public GameState CurrentState { get; private set; }
    public bool IsGameOver => CurrentState == GameState.GameOver;
    public bool IsPaused => CurrentState == GameState.Paused;

    public event EventHandler<MoneyChangedEventArgs> MoneyChanged;
    public event EventHandler<BaseHealthChangedEventArgs> BaseHealthChanged;
    public event EventHandler<GameStateChangedEventArgs> GameStateChanged;
    public event EventHandler GameOverEvent;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        currentMoney = startingMoney;
        currentBaseHealth = startingBaseHealth;
        CurrentState = GameState.Playing;

        Time.timeScale = 1f;
    }

    public void AddMoney(int amount) {
        if (amount <= 0 || IsGameOver)
            return;

        currentMoney += amount;
        NotifyMoneyChanged();

        Debug.Log("Dodano " + amount + " pieniędzy. Aktualne saldo: " + currentMoney);
    }

    public bool TrySpendMoney(int amount) {
        if (amount <= 0 || currentMoney < amount || IsGameOver)
            return false;

        currentMoney -= amount;
        NotifyMoneyChanged();

        Debug.Log("Wydano " + amount + ". Aktualne saldo: " + currentMoney);

        return true;
    }

    public void TakeBaseDamage(int damage) {
        if (damage <= 0 || IsGameOver || IsPaused)
            return;

        currentBaseHealth -= damage;
        currentBaseHealth = Mathf.Max(currentBaseHealth, 0);

        BaseHealthChanged?.Invoke(this, new BaseHealthChangedEventArgs(currentBaseHealth));

        Debug.Log("Baza otrzymała " + damage + " obrażeń. Pozostałe HP: " + currentBaseHealth);

        if (currentBaseHealth <= 0)
            GameOver();
    }

    public void PauseGame() {
        if (CurrentState != GameState.Playing)
            return;

        ChangeState(GameState.Paused);
    }

    public void ResumeGame() {
        if (CurrentState != GameState.Paused)
            return;

        ChangeState(GameState.Playing);
    }

    public void WinGame() {
        if (CurrentState != GameState.Playing)
            return;

        ChangeState(GameState.Victory);
        Debug.Log("VICTORY! Ukończono wszystkie fale!");
    }

    private void GameOver() {
        if (IsGameOver || CurrentState == GameState.Victory)
            return;

        ChangeState(GameState.GameOver);

        Debug.Log("GAME OVER! Baza została zniszczona!");

        GameOverEvent?.Invoke(this, EventArgs.Empty);
    }

    private void ChangeState(GameState newState) {
        if (CurrentState == newState)
            return;

        GameState previousState = CurrentState;
        CurrentState = newState;

        if (newState == GameState.Paused || newState == GameState.GameOver || newState == GameState.Victory)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;

        GameStateChanged?.Invoke(this, new GameStateChangedEventArgs(previousState, newState));
    }

    private void NotifyMoneyChanged() {
        MoneyChanged?.Invoke(this, new MoneyChangedEventArgs(currentMoney));
    }

    private void OnDestroy() {
        if (Instance == this) {
            Time.timeScale = 1f;
            Instance = null;
        }
    }
}

public class MoneyChangedEventArgs : EventArgs {
    public int CurrentMoney { get; }

    public MoneyChangedEventArgs(int currentMoney) {
        CurrentMoney = currentMoney;
    }
}

public class BaseHealthChangedEventArgs : EventArgs {
    public int CurrentHealth { get; }

    public BaseHealthChangedEventArgs(int currentHealth) {
        CurrentHealth = currentHealth;
    }
}

public class GameStateChangedEventArgs : EventArgs {
    public GameState PreviousState { get; }
    public GameState NewState { get; }

    public GameStateChangedEventArgs(GameState previousState, GameState newState) {
        PreviousState = previousState;
        NewState = newState;
    }
}
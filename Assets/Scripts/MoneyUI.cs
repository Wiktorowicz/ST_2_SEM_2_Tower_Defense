
using TMPro;
using UnityEngine;

public class MoneyUI : MonoBehaviour
{
    [SerializeField] private TMP_Text moneyText;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            return;
        }

        if (moneyText == null)
        {
            return;
        }

        GameManager.Instance.MoneyChanged += OnMoneyChanged;
        UpdateMoney(GameManager.Instance.CurrentMoney);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.MoneyChanged -= OnMoneyChanged;
    }

    private void OnMoneyChanged(object sender, MoneyChangedEventArgs e)
    {
        UpdateMoney(e.CurrentMoney);
    }

    private void UpdateMoney(int currentMoney)
    {
        if (moneyText != null)
            moneyText.text = "$: " + currentMoney;
    }
}

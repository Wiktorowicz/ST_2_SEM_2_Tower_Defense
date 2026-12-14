
using TMPro;
using UnityEngine;

public class BaseHealthUI : MonoBehaviour
{
    [SerializeField] private TMP_Text healthText;

    private void Start()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("BaseHealthUI: Nie znaleziono GameManagera!");
            return;
        }

        if (healthText == null)
        {
            Debug.LogError("BaseHealthUI: Nie przypisano tekstu HP!");
            return;
        }

        GameManager.Instance.BaseHealthChanged += OnBaseHealthChanged;

        UpdateHealth(GameManager.Instance.CurrentBaseHealth);
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.BaseHealthChanged -= OnBaseHealthChanged;
    }

    private void OnBaseHealthChanged(object sender, BaseHealthChangedEventArgs e)
    {
        UpdateHealth(e.CurrentHealth);
    }

    private void UpdateHealth(int currentHealth)
    {
        if (healthText != null)
            healthText.text = "Baza HP: " + currentHealth;
    }
}

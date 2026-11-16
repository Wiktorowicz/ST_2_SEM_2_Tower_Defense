using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    public void UpdateHealth(float currentHealth, float maxHealth)
    {
        if (fillImage == null)
            return;

        if (maxHealth <= 0f)
        {
            fillImage.fillAmount = 0f;
            return;
        }

        fillImage.fillAmount = Mathf.Clamp01(currentHealth / maxHealth);
    }
}
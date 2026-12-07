
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TowerSelectionUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform panel;

    [Header("Text References")]
    [SerializeField] private TMP_Text towerNameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text damageText;
    [SerializeField] private TMP_Text rangeText;
    [SerializeField] private TMP_Text fireRateText;
    [SerializeField] private TMP_Text upgradeCostText;
    [SerializeField] private TMP_Text sellValueText;

    [Header("Buttons")]
    [SerializeField] private Button upgradeButton;
    [SerializeField] private Button sellButton;

    [Header("Panel Position")]
    [SerializeField] private Vector2 panelOffset = new Vector2(250f, 100f);

    private Tower selectedTower;
    private Camera mainCamera;
    private RectTransform canvasRect;
    private GameManager gameManager;

    private void Awake()
    {
        mainCamera = Camera.main;

        if (canvas != null)
            canvasRect = canvas.GetComponent<RectTransform>();

        if (panel != null)
            panel.gameObject.SetActive(false);

        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(UpgradeSelectedTower);

        if (sellButton != null)
            sellButton.onClick.AddListener(SellSelectedTower);
    }

    private void Start()
    {
        gameManager = GameManager.Instance;

        if (gameManager != null)
            gameManager.MoneyChanged += OnMoneyChanged;

        Debug.Log("TowerSelectionUI uruchomiony.");
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
            HandleMouseClick();
    }

    private void LateUpdate()
    {
        if (selectedTower == null)
            return;

        if (panel != null && panel.gameObject.activeSelf)
            UpdatePanelPosition();
    }

    private void HandleMouseClick()
    {
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Kliknięcie w UI.");

            return;
        }

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("Nie znaleziono Main Camera!");
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            Mathf.Abs(mainCamera.transform.position.z)
        );

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(screenPosition);

        Collider2D[] hits = Physics2D.OverlapPointAll(worldPosition);

        Tower tower = null;

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
                continue;

            Tower foundTower = hit.GetComponentInParent<Tower>();

            if (foundTower != null)
            {
                tower = foundTower;
                break;
            }
        }

        if (tower != null)
        {
            Debug.Log("Wykryto wieżę: " + tower.name);
            SelectTower(tower);
            return;
        }

        Debug.Log("Nie wykryto wieży.");
        ClosePanel();
    }

    private void SelectTower(Tower tower)
    {
        if (tower == null)
            return;

        if (selectedTower != null && selectedTower != tower)
            selectedTower.SetSelected(false);

        selectedTower = tower;

        selectedTower.SetSelected(true);

        if (panel != null)
            panel.gameObject.SetActive(true);
        else
        {
            Debug.LogError("Nie przypisano TowerInfoPanel!");
            return;
        }

        RefreshPanel();
        UpdatePanelPosition();

        Debug.Log("Wybrano wieżę: " + tower.name);
    }

    private void RefreshPanel()
    {
        if (selectedTower == null)
            return;

        if (towerNameText != null)
            towerNameText.text = selectedTower.gameObject.name;

        if (levelText != null)
            levelText.text = "POZIOM " + selectedTower.Level;

        if (damageText != null)
            damageText.text = "Obrażenia: " +
                selectedTower.damage.ToString("F1");

        if (rangeText != null)
            rangeText.text = "Zasięg: " +
                selectedTower.range.ToString("F1");

        if (fireRateText != null)
            fireRateText.text = "Szybkość ataku: " +
                selectedTower.fireRate.ToString("F2");

        if (upgradeCostText != null)
        {
            upgradeCostText.text = selectedTower.CanUpgrade
                ? "ULEPSZENIE: " + selectedTower.UpgradeCost + "$"
                : "MAKSYMALNY POZIOM";
        }

        if (sellValueText != null)
            sellValueText.text = "ZWROT: " +
                selectedTower.SellValue + "$";

        if (upgradeButton != null)
        {
            bool canAfford =
                GameManager.Instance != null &&
                GameManager.Instance.CurrentMoney >= selectedTower.UpgradeCost;

            upgradeButton.interactable =
                selectedTower.CanUpgrade && canAfford;
        }
    }

    private void UpdatePanelPosition()
    {
        if (selectedTower == null ||
            canvasRect == null ||
            panel == null ||
            canvas == null ||
            mainCamera == null)
        {
            return;
        }

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(selectedTower.transform.position);

        if (screenPosition.z < 0f)
            return;

        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            uiCamera,
            out Vector2 localPosition))
        {
            panel.anchoredPosition = localPosition + panelOffset;
        }
    }

    private void UpgradeSelectedTower()
    {
        if (selectedTower == null)
            return;

        if (selectedTower.TryUpgrade())
        {
            RefreshPanel();
            Debug.Log("Wieża ulepszona!");
        }
    }

    private void SellSelectedTower()
    {
        if (selectedTower == null)
            return;

        Tower towerToSell = selectedTower;

        selectedTower = null;

        if (panel != null)
            panel.gameObject.SetActive(false);

        towerToSell.SellTower();
    }

    private void ClosePanel()
    {
        if (selectedTower != null)
            selectedTower.SetSelected(false);

        selectedTower = null;

        if (panel != null)
            panel.gameObject.SetActive(false);
    }

    private void OnMoneyChanged(object sender, MoneyChangedEventArgs e)
    {
        if (selectedTower != null)
            RefreshPanel();
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.MoneyChanged -= OnMoneyChanged;

        if (upgradeButton != null)
            upgradeButton.onClick.RemoveListener(UpgradeSelectedTower);

        if (sellButton != null)
            sellButton.onClick.RemoveListener(SellSelectedTower);
    }
}

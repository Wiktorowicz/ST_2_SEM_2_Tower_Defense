
using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [Header("Build Spot Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    public bool IsOccupied { get; private set; }

    private Color originalColor;
    private Tower placedTower;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (spriteRenderer != null)
            originalColor = spriteRenderer.color;
    }

    public void SetOccupied(bool occupied)
    {
        IsOccupied = occupied;

        if (spriteRenderer != null)
            spriteRenderer.enabled = !occupied;
    }

    public void SetHighlight(bool highlighted)
    {
        if (spriteRenderer == null || IsOccupied)
            return;

        spriteRenderer.color = highlighted
            ? Color.green
            : originalColor;
    }

    public bool TryBuild(GameObject towerPrefab)
    {
        if (IsOccupied)
            return false;

        if (towerPrefab == null)
        {
            Debug.LogError("Nie przypisano prefabu wieży!");
            return false;
        }

        Tower prefabTower = towerPrefab.GetComponent<Tower>();

        if (prefabTower == null)
        {
            Debug.LogError("Prefab nie posiada komponentu Tower!");
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("Nie znaleziono GameManagera!");
            return false;
        }

        if (!GameManager.Instance.TrySpendMoney(prefabTower.PurchaseCost))
        {
            Debug.Log("Za mało pieniędzy na zakup wieży!");
            return false;
        }

        GameObject towerObject = Instantiate(
            towerPrefab,
            transform.position,
            towerPrefab.transform.rotation
        );

        towerObject.name = towerPrefab.name;

        placedTower = towerObject.GetComponent<Tower>();
        placedTower.SetBuildSpot(this);

        SetOccupied(true);

        Debug.Log("Postawiono wieżę: " + towerObject.name);

        return true;
    }

    public void ClearTower(Tower tower)
    {
        if (placedTower != tower)
            return;

        placedTower = null;
        SetOccupied(false);

        if (spriteRenderer != null)
            spriteRenderer.color = originalColor;

        Debug.Log("Pole budowania ponownie dostępne.");
    }
}

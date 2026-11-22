
using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [Header("Build Spot Settings")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    public bool IsOccupied { get; private set; }

    private Color originalColor;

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

        GameObject tower = Instantiate(
            towerPrefab,
            transform.position,
            towerPrefab.transform.rotation
        );

        tower.name = towerPrefab.name;

        IsOccupied = true;

        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        Debug.Log("Postawiono wieżę: " + tower.name);

        return true;
    }
}

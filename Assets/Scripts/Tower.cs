
using UnityEngine;

public class Tower : MonoBehaviour
{
    [Header("Tower Stats")]
    public float range = 4f;
    public float damage = 25f;
    public float fireRate = 1f;

    [Header("Tower Settings")]
    [SerializeField] private int purchaseCost = 100;
    [SerializeField] private int baseUpgradeCost = 50;
    [SerializeField] private float upgradeCostMultiplier = 1.5f;
    [SerializeField] private int maxLevel = 4;
    [SerializeField] private float sellRefundPercent = 0.5f;

    [Header("Upgrade Settings")]
    [SerializeField] private float damageMultiplier = 1.4f;
    [SerializeField] private float rangeIncrease = 0.5f;
    [SerializeField] private float fireRateMultiplier = 1.15f;

    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public Transform projectileParent;

    [Header("Enemy Settings")]
    public LayerMask enemyLayer;

    [Header("Range Visual")]
    [SerializeField] private Color rangeColor = new Color(0.2f, 0.8f, 1f, 0.45f);
    [SerializeField] private float rangeLineWidth = 0.04f;
    [SerializeField] private int rangeSegments = 64;

    private float fireTimer;

    private int level = 1;
    private int totalInvested;

    private BuildSpot buildSpot;
    private LineRenderer rangeRenderer;
    private Material rangeMaterial;

    public int Level => level;
    public int PurchaseCost => purchaseCost;
    public int TotalInvested => totalInvested;

    public int UpgradeCost =>
        Mathf.RoundToInt(baseUpgradeCost * Mathf.Pow(upgradeCostMultiplier, level - 1));

    public int SellValue =>
        Mathf.FloorToInt(totalInvested * sellRefundPercent);

    public bool CanUpgrade => level < maxLevel;

    private void Awake()
    {
        totalInvested = purchaseCost;
        CreateRangeVisual();
    }

    private void Update()
    {
        fireTimer -= Time.deltaTime;

        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            range,
            enemyLayer
        );

        Enemy target = null;
        float closestDistance = Mathf.Infinity;

        foreach (Collider2D enemyCollider in enemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();

            if (enemy == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                target = enemy;
            }
        }

        if (target != null && fireTimer <= 0f)
        {
            Shoot(target);
            fireTimer = 1f / Mathf.Max(fireRate, 0.01f);
        }
    }

    private void Shoot(Enemy target)
    {
        if (projectilePrefab == null)
            return;

        GameObject projectile = Instantiate(
            projectilePrefab,
            transform.position,
            Quaternion.identity,
            projectileParent
        );

        Projectile projectileScript =
            projectile.GetComponent<Projectile>();

        if (projectileScript != null)
            projectileScript.Initialize(target, damage);
    }

    public void SetBuildSpot(BuildSpot spot)
    {
        buildSpot = spot;
    }

    public bool TryUpgrade()
    {
        if (!CanUpgrade)
            return false;

        if (GameManager.Instance == null)
            return false;

        int cost = UpgradeCost;

        if (!GameManager.Instance.TrySpendMoney(cost))
        {
            Debug.Log("Za mało pieniędzy na ulepszenie!");
            return false;
        }

        totalInvested += cost;

        level++;

        damage *= damageMultiplier;
        range += rangeIncrease;
        fireRate *= fireRateMultiplier;

        UpdateRangeVisual();

        Debug.Log(
            "Wieża ulepszona! Poziom: " + level +
            " | Obrażenia: " + damage +
            " | Zasięg: " + range +
            " | Szybkość: " + fireRate
        );

        return true;
    }

    public void SellTower()
    {
        int refund = SellValue;

        SetSelected(false);

        if (buildSpot != null)
            buildSpot.ClearTower(this);

        if (GameManager.Instance != null)
            GameManager.Instance.AddMoney(refund);

        Debug.Log("Sprzedano wieżę za " + refund + "$");

        Destroy(gameObject);
    }

    public void SetSelected(bool selected)
    {
        if (rangeRenderer != null)
            rangeRenderer.enabled = selected;
    }

    private void CreateRangeVisual()
    {
        GameObject rangeObject = new GameObject("RangeVisual");
        rangeObject.transform.SetParent(transform);

        rangeRenderer = rangeObject.AddComponent<LineRenderer>();

        Shader shader = Shader.Find("Sprites/Default");

        if (shader == null)
            shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");

        if (shader != null)
        {
            rangeMaterial = new Material(shader);
            rangeRenderer.material = rangeMaterial;
        }

        rangeRenderer.useWorldSpace = true;
        rangeRenderer.loop = true;
        rangeRenderer.positionCount = rangeSegments;

        rangeRenderer.startWidth = rangeLineWidth;
        rangeRenderer.endWidth = rangeLineWidth;

        rangeRenderer.startColor = rangeColor;
        rangeRenderer.endColor = rangeColor;

        rangeRenderer.sortingOrder = 20;
        rangeRenderer.enabled = false;

        UpdateRangeVisual();
    }

    private void UpdateRangeVisual()
    {
        if (rangeRenderer == null)
            return;

        rangeRenderer.positionCount = rangeSegments;

        for (int i = 0; i < rangeSegments; i++)
        {
            float angle = i * Mathf.PI * 2f / rangeSegments;

            Vector3 position = transform.position + new Vector3(
                Mathf.Cos(angle) * range,
                Mathf.Sin(angle) * range,
                0f
            );

            rangeRenderer.SetPosition(i, position);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, range);
    }

    private void OnDestroy()
    {
        if (rangeMaterial != null)
            Destroy(rangeMaterial);
    }
}

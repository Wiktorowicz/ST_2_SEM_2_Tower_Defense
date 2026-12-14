
using System;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float speed = 1.5f;
    [SerializeField] private int moneyReward = 10;
    [SerializeField] private int baseDamage = 1;

    private float currentHealth;
    private Path path;
    private int waypointIndex = 0;
    private HealthBar healthBar;
    private bool isDead;

    public event EventHandler EnemyRemoved;

    private void Awake()
    {
        healthBar = GetComponentInChildren<HealthBar>();
    }

    private void Start()
    {
        currentHealth = maxHealth;
        path = FindFirstObjectByType<Path>();

        if (healthBar != null)
            healthBar.UpdateHealth(currentHealth, maxHealth);
    }

    private void Update()
    {
        if (isDead || path == null || path.waypoints == null || path.waypoints.Length == 0)
            return;

        Transform target = path.waypoints[waypointIndex];

        Vector2 direction = (target.position - transform.position).normalized;

        if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        transform.position = Vector2.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        if (Vector2.Distance(transform.position, target.position) < 0.05f)
        {
            waypointIndex++;

            if (waypointIndex >= path.waypoints.Length)
                ReachBase();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;

        if (healthBar != null)
            healthBar.UpdateHealth(currentHealth, maxHealth);

        Debug.Log("Przeciwnik otrzymał " + damage + " obrażeń. HP: " + currentHealth);

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (GameManager.Instance != null)
            GameManager.Instance.AddMoney(moneyReward);

        Debug.Log("Przeciwnik zginął!");

        EnemyRemoved?.Invoke(this, EventArgs.Empty);

        Destroy(gameObject);
    }

    private void ReachBase()
    {
        if (isDead)
            return;

        isDead = true;

        if (GameManager.Instance != null)
            GameManager.Instance.TakeBaseDamage(baseDamage);

        Debug.Log("Przeciwnik dotarł do bazy!");

        EnemyRemoved?.Invoke(this, EventArgs.Empty);

        Destroy(gameObject);
    }
}

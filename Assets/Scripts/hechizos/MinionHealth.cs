using UnityEngine;

/// <summary>
/// Gestiona la vida de un minion invocado y notifica al MinionFlockManager al morir.
/// </summary>
public class MinionHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 50f;

    private float currentHealth;
    private MinionFlockManager manager;
    private ZombieFlockUnit flockUnit;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
        flockUnit = GetComponent<ZombieFlockUnit>();
    }

    public void Configurar(float vidaMaxima, MinionFlockManager flockManager)
    {
        maxHealth = Mathf.Max(1f, vidaMaxima);
        currentHealth = maxHealth;
        manager = flockManager;
        if (flockUnit == null)
            flockUnit = GetComponent<ZombieFlockUnit>();
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        currentHealth -= amount;
        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            if (manager != null && flockUnit != null)
                manager.DesregistrarZombie(flockUnit);

            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (manager != null && flockUnit != null)
            manager.DesregistrarZombie(flockUnit);
    }
}

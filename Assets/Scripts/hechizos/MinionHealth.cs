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
    private Animator animator;
    private Rigidbody rb;
    private bool isDying;

    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool IsDead => currentHealth <= 0f;

    private void Awake()
    {
        currentHealth = maxHealth;
        flockUnit = GetComponent<ZombieFlockUnit>();
        animator = GetComponentInChildren<Animator>();
        rb = GetComponent<Rigidbody>();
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
        if (IsDead || isDying || amount <= 0f) return;

        currentHealth -= amount;
        if (currentHealth <= 0f)
            Die();
    }

    public void Die()
    {
        if (isDying) return;
        isDying = true;
        currentHealth = 0f;

        if (manager != null && flockUnit != null)
            manager.DesregistrarZombie(flockUnit);

        if (flockUnit != null)
            flockUnit.enabled = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        if (animator != null)
            animator.SetTrigger("Morir");

        Destroy(gameObject, 1.1f);
    }

    private void OnDestroy()
    {
        if (manager != null && flockUnit != null)
            manager.DesregistrarZombie(flockUnit);
    }
}

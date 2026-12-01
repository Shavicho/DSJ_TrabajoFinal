using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 30f;
    private float currentHealth;
    
    // Referencia al script de movimiento
    private EnemyBase guardScript;

    void Start()
    {
        currentHealth = maxHealth;
        guardScript = GetComponent<EnemyBase>();
    }

    public void AplicarMultiplicadorVida(float multVida)
    {
        if (multVida <= 0f) return;
        maxHealth *= multVida;
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= amount;

        // Si recibe dao, se pone en modo persecucin automticamente
        if (guardScript != null)
        {
            guardScript.currentState = EnemyBase.State.SEEK;
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        Destroy(gameObject);
        // Ms adelante: soltar carta/loot aqu
    }
}
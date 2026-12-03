using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float damage = 15f;
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifeTime = 3f;

    private Vector3 direction;
    private bool isEnemyProjectile;
    private bool esCritico;

    public void Init(Vector3 dir, float dmg, bool isEnemy = false, bool critico = false)
    {
        direction = dir.normalized;
        damage = dmg;
        isEnemyProjectile = isEnemy;
        esCritico = critico;
        if (esCritico)
        {
            transform.localScale *= 1.35f;
        }
        Destroy(gameObject, lifeTime); 
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        // Si lo disparó tu jugador y choca con un enemigo
        if (!isEnemyProjectile && other.CompareTag("Enemy"))
        {
            // Busca la vida en el objeto tocado O en su padre
            EnemyHealth enemyHealth = other.GetComponentInParent<EnemyHealth>();
            if (enemyHealth != null)
            {
                if (esCritico)
                {
                    Debug.Log($"<color=#FFD700>[CRÍTICO!]</color> Proyectil infligió {damage:0.#} de daño.");
                }
                enemyHealth.TakeDamage(damage);
                HechizoBase.AplicarRoboVidaHechizo(damage);
            }
            Destroy(gameObject);
        }
        // Si lo disparó el mago enemigo y choca con el jugador o un zombie invocado
        else if (isEnemyProjectile && other.CompareTag("Player"))
        {
            // Busca las stats en el cilindro tocado O en su padre
            PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (isEnemyProjectile && other.GetComponentInParent<MinionHealth>() != null)
        {
            MinionHealth minionHealth = other.GetComponentInParent<MinionHealth>();
            if (!minionHealth.IsDead)
                minionHealth.TakeDamage(damage);
            Destroy(gameObject);
        }
        // Destruir el proyectil si choca con una pared
        else if (other.CompareTag("Pared") || other.gameObject.layer == LayerMask.NameToLayer("Paredes"))
        {
            Destroy(gameObject);
        }
    }
}
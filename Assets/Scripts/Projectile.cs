using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float damage = 15f;
    [SerializeField] private float speed = 15f;
    [SerializeField] private float lifeTime = 3f;

    private Vector3 direction;

    public void Init(Vector3 dir, float dmg)
    {
        direction = dir.normalized;
        damage = dmg;
        Destroy(gameObject, lifeTime); // se autodestruye si no choca con nada
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
    }
}
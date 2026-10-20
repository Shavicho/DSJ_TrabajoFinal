using UnityEngine;

public class EnemyGuard : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private float maxForce = 8f;
    [SerializeField] private float detectionRadius = 8f;
    [SerializeField] private float slowRadius = 5f;
    [SerializeField] private float loseRadius = 12f; // NUEVO: a qué distancia deja de perseguir

    [Header("Comportamiento al perder al jugador")]
    [SerializeField] private bool wanderWhenIdle = true; // true = deambula, false = se queda quieto

    [Header("Wander")]
    [SerializeField] private float wanderDistance = 4f;
    [SerializeField] private float wanderRadius = 2.5f;
    [SerializeField] private float wanderJitter = 80f;

    [Header("Referencias")]
    [SerializeField] private Transform player;

    [Header("Daño de contacto")]
    [SerializeField] private float damageAmount = 10f;
    [SerializeField] private float damageRadius = 1.2f;
    [SerializeField] private float damageCooldown = 1f;
    [SerializeField] private PlayerStats playerStats;

    private Vector3 velocity;
    private Vector3 desired;
    private float wanderAngle;
    private float lastDamageTime = -999f;

    public enum State { IDLE, WANDER, SEEK }
    public State currentState = State.WANDER;

    void Start()
    {
        float randomAngle = Random.Range(0f, 360f);
        velocity = Quaternion.Euler(0, randomAngle, 0) * Vector3.forward * (maxSpeed * 0.5f);
        wanderAngle = Random.Range(0f, 360f);

        // Si este enemigo no deambula, empieza quieto
        if (!wanderWhenIdle)
            currentState = State.IDLE;
    }

    void Update()
    {
        float distance = Vector3.Distance(transform.position, player.position);

        Vector3 steering = Vector3.zero;

        // Decide el estado según la distancia y si ya estaba persiguiendo
        if (distance <= detectionRadius)
        {
            currentState = State.SEEK;
        }
        else if (currentState == State.SEEK && distance > loseRadius)
        {
            // Se alejó lo suficiente: vuelve a su comportamiento base
            currentState = wanderWhenIdle ? State.WANDER : State.IDLE;
        }
	if (distance <= damageRadius && Time.time >= lastDamageTime + damageCooldown)
	{
    		playerStats.TakeDamage(damageAmount);
    		lastDamageTime = Time.time;
	}

        // Ejecuta el comportamiento según el estado actual
        switch (currentState)
        {
            case State.SEEK:
                steering = SeekArrive(player.position);
                break;
            case State.WANDER:
                steering = Wander();
                break;
            case State.IDLE:
                // Frena suavemente hasta quedar quieto (steering hacia velocidad cero)
                steering = Vector3.ClampMagnitude(-velocity, maxForce);
                break;
        }

        velocity += steering * Time.deltaTime;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        transform.position += velocity * Time.deltaTime;

        if (velocity.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(velocity);
        }
    }

    Vector3 SeekArrive(Vector3 target)
    {
        Vector3 offset = target - transform.position;
        offset.y = 0f;
        float dist = offset.magnitude;

        float speed = maxSpeed;
        if (dist < slowRadius)
        {
            speed = maxSpeed * (dist / slowRadius);
        }

        desired = offset.normalized * speed;
        Vector3 steer = desired - velocity;
        return Vector3.ClampMagnitude(steer, maxForce);
    }

    Vector3 Wander()
    {
        wanderAngle += Random.Range(-wanderJitter, wanderJitter) * Time.deltaTime;

        Vector3 forward = velocity.sqrMagnitude > 0.1f ? velocity.normalized : transform.forward;
        Vector3 circleCenter = transform.position + forward * wanderDistance;

        Vector3 displacement = Quaternion.Euler(0, wanderAngle, 0) * Vector3.forward * wanderRadius;
        Vector3 target = circleCenter + displacement;

        desired = (target - transform.position).normalized * maxSpeed;
        Vector3 steer = desired - velocity;
        return Vector3.ClampMagnitude(steer, maxForce);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, slowRadius);
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, loseRadius);
    }
}
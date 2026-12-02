using UnityEngine;

public abstract class EnemyBase : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] protected float maxSpeed = 5f;
    [SerializeField] protected float maxForce = 8f;
    [SerializeField] protected float detectionRadius = 8f;
    [SerializeField] protected float slowRadius = 5f;
    [SerializeField] protected float loseRadius = 12f;

    [Header("Comportamiento al perder al jugador")]
    [SerializeField] protected bool wanderWhenIdle = true;

    [Header("Wander")]
    [SerializeField] protected float wanderDistance = 4f;
    [SerializeField] protected float wanderRadius = 2.5f;
    [SerializeField] protected float wanderJitter = 80f;

    [Header("Patrullaje (Waypoints)")]
    [SerializeField] protected float distanciaLlegada = 1.5f;
    [SerializeField] protected float factorVelocidadPatrulla = 0.5f;
    protected Transform[] waypoints;   // igual que en FollowWP del lab
    protected int currentWP;
    protected bool TieneRuta => waypoints != null && waypoints.Length > 0;

    [Header("Referencias")]
    [SerializeField] protected Transform player;

    [Header("Animación")]
    [SerializeField] protected Animator animator;

    [Header("Ataque")]
    [SerializeField] protected float damageAmount = 10f;
    [SerializeField] protected float damageRadius = 1.2f;
    [SerializeField] protected float damageCooldown = 1f;
    protected PlayerStats playerStats;
    protected Transform objetivoActual;
    protected MinionHealth objetivoMinion;

    protected Vector3 velocity;
    protected Vector3 desired;
    protected float wanderAngle;
    protected float lastDamageTime = -999f;

    public enum State { IDLE, WANDER, SEEK, PATROL }
    public State currentState = State.WANDER;

    protected Rigidbody rb;

    public void AplicarMultiplicadoresCombate(float multDano, float multVelocidad)
    {
        if (multDano > 0f)
            damageAmount *= multDano;
        if (multVelocidad > 0f)
            maxSpeed *= multVelocidad;
    }

    protected virtual void Start()
    {
        float randomAngle = Random.Range(0f, 360f);
        velocity = Quaternion.Euler(0, randomAngle, 0) * Vector3.forward * (maxSpeed * 0.5f);
        wanderAngle = Random.Range(0f, 360f);
        rb = GetComponent<Rigidbody>();
        if (animator == null) animator = GetComponentInChildren<Animator>();

        if (!wanderWhenIdle && !TieneRuta) currentState = State.IDLE;
    }

    protected virtual void Update()
    {
        if (player == null) return;

        ActualizarObjetivoActual();
        Transform target = objetivoActual != null ? objetivoActual : player;

        float distance = Vector3.Distance(transform.position, target.position);
        Vector3 steering = Vector3.zero;

        if (distance <= detectionRadius)
        {
            currentState = State.SEEK;
        }
        else if (currentState == State.SEEK && distance > loseRadius)
        {
            if (TieneRuta)
            {
                currentWP = WaypointMasCercano();
                currentState = State.PATROL;
            }
            else
            {
                currentState = wanderWhenIdle ? State.WANDER : State.IDLE;
            }
        }

        // 1. Delegamos el ataque a las clases hijas
        RealizarAtaque(distance);

        // 2. Evaluamos si el hijo decidió que debe quedarse quieto para atacar
        if (DebeDetenerseParaAtacar(distance))
        {
            rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0); // Frena en seco
            MirarAlObjetivo(); // Se voltea hacia su objetivo para disparar
            if (animator != null) animator.SetFloat("Velocidad", 0f);
            return; // Corta el Update aquí para que no siga caminando
        }

        switch (currentState)
        {
            case State.SEEK: steering = SeekArrive(target.position); break;
            case State.WANDER: steering = Wander(); break;
            case State.PATROL: steering = Patrullar(); break;
            case State.IDLE: steering = Vector3.ClampMagnitude(-velocity, maxForce); break;
        }

        velocity += steering * Time.deltaTime;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);
        rb.linearVelocity = new Vector3(velocity.x, rb.linearVelocity.y, velocity.z);

        if (velocity.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(velocity);

        if (animator != null)
        {
            animator.SetFloat("Velocidad", velocity.magnitude);
        }
    }

    protected void ActualizarObjetivoActual()
    {
        objetivoActual = player;
        objetivoMinion = null;
        float mejorDist = player != null ? Vector3.Distance(transform.position, player.position) : float.MaxValue;

        Collider[] hits = Physics.OverlapSphere(transform.position, detectionRadius);
        foreach (Collider col in hits)
        {
            MinionHealth minion = col.GetComponentInParent<MinionHealth>();
            if (minion == null || minion.IsDead) continue;

            float d = Vector3.Distance(transform.position, minion.transform.position);
            if (d < mejorDist)
            {
                mejorDist = d;
                objetivoActual = minion.transform;
                objetivoMinion = minion;
            }
        }
    }

    // Funciones que los hijos deben configurar
    protected abstract void RealizarAtaque(float distance);
    protected virtual bool DebeDetenerseParaAtacar(float distance) { return false; }

    protected void MirarAlJugador()
    {
        MirarAlObjetivo();
    }

    protected void MirarAlObjetivo()
    {
        Transform target = objetivoActual != null ? objetivoActual : player;
        if (target == null) return;

        Vector3 dir = (target.position - transform.position).normalized;
        dir.y = 0;
        if (dir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.LookRotation(dir);
    }

    public void Inicializar(Transform targetJugador)
    {
        player = targetJugador;
        playerStats = targetJugador.GetComponent<PlayerStats>();
    }

    // ---------- WAYPOINTS ----------
    public void AsignarRuta(Transform[] puntos, int indiceInicial = 0)
    {
        waypoints = puntos;
        currentWP = TieneRuta ? indiceInicial % puntos.Length : 0;
        if (TieneRuta) currentState = State.PATROL;
    }

    protected Vector3 Patrullar()
    {
        Vector3 offset = waypoints[currentWP].position - transform.position;
        offset.y = 0f;

        // Igual que en el lab: si llegó al waypoint, pasa al siguiente (circuito cerrado)
        if (offset.magnitude < distanciaLlegada)
        {
            currentWP = (currentWP + 1) % waypoints.Length;
            offset = waypoints[currentWP].position - transform.position;
            offset.y = 0f;
        }

        desired = offset.normalized * (maxSpeed * factorVelocidadPatrulla);
        return Vector3.ClampMagnitude(desired - velocity, maxForce);
    }

    protected int WaypointMasCercano()
    {
        int mejor = 0;
        float mejorDist = float.MaxValue;
        for (int i = 0; i < waypoints.Length; i++)
        {
            float d = (waypoints[i].position - transform.position).sqrMagnitude;
            if (d < mejorDist) { mejorDist = d; mejor = i; }
        }
        return mejor;
    }

    // Steering Behaviors intactos
    protected Vector3 SeekArrive(Vector3 target)
    {
        Vector3 offset = target - transform.position;
        offset.y = 0f;
        float dist = offset.magnitude;
        float speed = maxSpeed;
        if (dist < slowRadius) speed = maxSpeed * (dist / slowRadius);
        desired = offset.normalized * speed;
        return Vector3.ClampMagnitude(desired - velocity, maxForce);
    }

    protected Vector3 Wander()
    {
        wanderAngle += Random.Range(-wanderJitter, wanderJitter) * Time.deltaTime;
        Vector3 forward = velocity.sqrMagnitude > 0.1f ? velocity.normalized : transform.forward;
        Vector3 circleCenter = transform.position + forward * wanderDistance;
        Vector3 displacement = Quaternion.Euler(0, wanderAngle, 0) * Vector3.forward * wanderRadius;
        desired = (circleCenter + displacement - transform.position).normalized * maxSpeed;
        return Vector3.ClampMagnitude(desired - velocity, maxForce);
    }

    protected void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red; Gizmos.DrawWireSphere(transform.position, detectionRadius);
        Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, slowRadius);
        Gizmos.color = Color.cyan; Gizmos.DrawWireSphere(transform.position, loseRadius);
    }
}
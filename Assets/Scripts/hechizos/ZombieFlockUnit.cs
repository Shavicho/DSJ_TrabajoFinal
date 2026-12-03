using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Unidad de zombie con Flocking en el plano XZ (Unity 6+ rb.linearVelocity) y combate cuerpo a cuerpo.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(MinionHealth))]
public class ZombieFlockUnit : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float maxSpeed = 5.5f;
    [SerializeField] private float maxForce = 20f;
    [SerializeField] private float playerFollowStopRadius = 2.5f;
    [SerializeField] private float maxPlayerLeashDistance = 11f;
    [SerializeField] private float returnToPlayerDistance = 4f;

    [Header("Combate")]
    [SerializeField] private float enemyDetectionRadius = 10f;
    [SerializeField] private float attackRange = 1.6f;
    [SerializeField] private float attackDamage = 12f;
    [SerializeField] private float attackCooldown = 1.0f;
    [SerializeField] private float minAttackCooldown = 0.25f;

    [Header("Visual")]
    [SerializeField] private Color tinteAliado = new Color(0.55f, 0.95f, 0.85f, 1f);

    private static readonly float[] AngulosEvitacion = { -35f, -17f, 0f, 17f, 35f };

    private Rigidbody rb;
    private Animator animator;
    private MinionFlockManager manager;
    private Transform player;
    private NavMeshAgent playerAgent;
    private EnemyHealth objetivoEnemigo;
    private Vector3 velocity;
    private float baseMaxSpeed;
    private float lastAttackTime = -999f;
    private bool regresandoAlJugador;

    public Vector3 Velocity => velocity;

    private void Awake()
    {
        baseMaxSpeed = maxSpeed;
        rb = GetComponent<Rigidbody>();
        rb.constraints |= RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        animator = GetComponentInChildren<Animator>();
        AplicarTinteAliado();
    }

    private void AplicarTinteAliado()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        foreach (Renderer rend in renderers)
        {
            if (rend.gameObject == gameObject) continue;

            Material[] mats = rend.materials;
            for (int i = 0; i < mats.Length; i++)
            {
                Material mat = mats[i];
                if (mat == null) continue;

                if (mat.HasProperty("baseColorFactor"))
                    mat.SetColor("baseColorFactor", mat.GetColor("baseColorFactor") * tinteAliado);
                else if (mat.HasProperty("_BaseColor"))
                    mat.SetColor("_BaseColor", mat.GetColor("_BaseColor") * tinteAliado);
                else if (mat.HasProperty("_Color"))
                    mat.SetColor("_Color", mat.GetColor("_Color") * tinteAliado);
            }
        }
    }

    public void Configurar(Transform playerTransform, MinionFlockManager flockManager, float damage, float cooldown)
    {
        player = playerTransform;
        playerAgent = player != null ? player.GetComponent<NavMeshAgent>() : null;
        manager = flockManager;
        attackDamage = Mathf.Max(1f, damage);
        attackCooldown = Mathf.Max(minAttackCooldown, cooldown);

        float randomAngle = Random.Range(0f, 360f);
        velocity = Quaternion.Euler(0f, randomAngle, 0f) * Vector3.forward * (maxSpeed * 0.4f);

        if (manager != null)
            manager.RegistrarZombie(this);
    }

    private void Update()
    {
        if (manager == null) return;

        ActualizarEstadoCorrea();
        float velocidadBase = playerAgent != null ? playerAgent.speed : baseMaxSpeed;
        maxSpeed = regresandoAlJugador ? velocidadBase + 0.8f : velocidadBase;
        ActualizarObjetivoEnemigo();

        Vector3 steering = Vector3.zero;
        if (regresandoAlJugador && player != null)
        {
            steering += CalcularSeparacion() * (manager.AvoidanceWeight * 0.5f);
            steering += CalcularEvitacionObstaculos() * manager.ObstacleWeight;
            steering += Seek(player.position) * (manager.FollowTargetWeight * 2f);
        }
        else
        {
            steering += CalcularCohesion() * manager.CohesionWeight;
            steering += CalcularSeparacion() * manager.AvoidanceWeight;
            steering += CalcularAlineamiento() * manager.AlignmentWeight;
            steering += CalcularEvitacionObstaculos() * manager.ObstacleWeight;
            steering += CalcularSeguimientoObjetivo() * manager.FollowTargetWeight;
        }
        steering.y = 0f;

        velocity += steering * Time.deltaTime;
        velocity.y = 0f;
        velocity = Vector3.ClampMagnitude(velocity, maxSpeed);

        rb.linearVelocity = new Vector3(velocity.x, 0f, velocity.z);

        if (animator != null)
            animator.SetFloat("Velocidad", rb.linearVelocity.magnitude);

        IntentarAtacarEnemigo();
        ActualizarRotacion();
    }

    private void ActualizarEstadoCorrea()
    {
        if (player == null)
        {
            regresandoAlJugador = false;
            return;
        }

        float distJugador = DistanciaXZ(transform.position, player.position);
        if (!regresandoAlJugador && distJugador > maxPlayerLeashDistance)
        {
            regresandoAlJugador = true;
            objetivoEnemigo = null;
        }
        else if (regresandoAlJugador && distJugador <= returnToPlayerDistance)
        {
            regresandoAlJugador = false;
        }
    }

    private void ActualizarObjetivoEnemigo()
    {
        if (regresandoAlJugador)
        {
            objetivoEnemigo = null;
            return;
        }

        if (objetivoEnemigo != null)
        {
            float distActual = DistanciaXZ(transform.position, objetivoEnemigo.transform.position);
            if (distActual <= enemyDetectionRadius * 1.3f && TieneLineaDeVision(objetivoEnemigo.transform.position))
                return;

            objetivoEnemigo = null;
        }

        Collider[] hits = Physics.OverlapSphere(transform.position, enemyDetectionRadius);
        float mejorDist = float.MaxValue;
        EnemyHealth mejorEnemigo = null;

        foreach (Collider col in hits)
        {
            EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
            if (enemy == null) continue;
            if (!TieneLineaDeVision(enemy.transform.position)) continue;

            float d = DistanciaXZ(transform.position, enemy.transform.position);
            if (d < mejorDist)
            {
                mejorDist = d;
                mejorEnemigo = enemy;
            }
        }

        objetivoEnemigo = mejorEnemigo;
    }

    private bool TieneLineaDeVision(Vector3 destino)
    {
        if (manager.ObstacleLayer.value == 0) return true;

        Vector3 origen = transform.position + Vector3.up * 0.5f;
        Vector3 objetivo = destino + Vector3.up * 0.5f;
        return !Physics.Linecast(origen, objetivo, manager.ObstacleLayer);
    }

    private void IntentarAtacarEnemigo()
    {
        if (objetivoEnemigo == null) return;

        float dist = DistanciaXZ(transform.position, objetivoEnemigo.transform.position);
        AmuletoManager amuleto = AmuletoManager.Instance;
        float cooldownEfectivo = attackCooldown;
        if (amuleto != null && amuleto.VelocidadAtaqueInvocacionesTotal > 0f)
        {
            cooldownEfectivo = Mathf.Max(minAttackCooldown, attackCooldown / (1f + amuleto.VelocidadAtaqueInvocacionesTotal / 100f));
        }

        if (dist <= attackRange && Time.time >= lastAttackTime + cooldownEfectivo)
        {
            float danoFinal = attackDamage;
            if (amuleto != null)
            {
                float multCritico = amuleto.CalcularMultiplicadorCritico(out bool esCritico);
                danoFinal *= multCritico;
                if (esCritico)
                {
                    Debug.Log($"<color=#FFD700>[CRÍTICO!]</color> Zombi infligió {danoFinal:0.#} de daño.");
                }
            }

            objetivoEnemigo.TakeDamage(danoFinal);
            if (animator != null)
                animator.SetTrigger("Atacar");
            lastAttackTime = Time.time;
        }
    }

    private Vector3 CalcularCohesion()
    {
        IReadOnlyList<ZombieFlockUnit> vecinos = manager.ZombiesVivos;
        Vector3 centro = Vector3.zero;
        int count = 0;

        for (int i = 0; i < vecinos.Count; i++)
        {
            ZombieFlockUnit otro = vecinos[i];
            if (otro == null || otro == this) continue;

            float d = DistanciaXZ(transform.position, otro.transform.position);
            if (d > 0f && d <= manager.CohesionDistance)
            {
                centro += otro.transform.position;
                count++;
            }
        }

        if (count == 0) return Vector3.zero;
        centro /= count;
        return Seek(centro);
    }

    private Vector3 CalcularSeparacion()
    {
        IReadOnlyList<ZombieFlockUnit> vecinos = manager.ZombiesVivos;
        Vector3 fuerza = Vector3.zero;
        int count = 0;

        for (int i = 0; i < vecinos.Count; i++)
        {
            ZombieFlockUnit otro = vecinos[i];
            if (otro == null || otro == this) continue;

            Vector3 diff = transform.position - otro.transform.position;
            diff.y = 0f;
            float d = diff.magnitude;

            if (d > 0.001f && d <= manager.AvoidanceDistance)
            {
                fuerza += diff.normalized / d;
                count++;
            }
        }

        if (count == 0) return Vector3.zero;
        fuerza /= count;
        Vector3 desired = fuerza.normalized * maxSpeed;
        return Vector3.ClampMagnitude(desired - velocity, maxForce);
    }

    private Vector3 CalcularAlineamiento()
    {
        IReadOnlyList<ZombieFlockUnit> vecinos = manager.ZombiesVivos;
        Vector3 promedioVel = Vector3.zero;
        int count = 0;

        for (int i = 0; i < vecinos.Count; i++)
        {
            ZombieFlockUnit otro = vecinos[i];
            if (otro == null || otro == this) continue;

            float d = DistanciaXZ(transform.position, otro.transform.position);
            if (d > 0f && d <= manager.AlignmentDistance)
            {
                promedioVel += otro.Velocity;
                count++;
            }
        }

        if (count == 0) return Vector3.zero;
        promedioVel /= count;
        promedioVel.y = 0f;
        if (promedioVel.sqrMagnitude < 0.001f) return Vector3.zero;

        Vector3 desired = promedioVel.normalized * maxSpeed;
        return Vector3.ClampMagnitude(desired - velocity, maxForce);
    }

    private Vector3 CalcularEvitacionObstaculos()
    {
        if (manager.ObstacleLayer.value == 0) return Vector3.zero;

        Vector3 forward = velocity.sqrMagnitude > 0.01f ? velocity.normalized : transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        Vector3 origen = transform.position + Vector3.up * 0.5f;
        float dist = manager.ObstacleDistance;

        Vector3 evasion = Vector3.zero;
        for (int i = 0; i < AngulosEvitacion.Length; i++)
        {
            Vector3 dir = Quaternion.Euler(0f, AngulosEvitacion[i], 0f) * forward;
            if (Physics.Raycast(origen, dir, out RaycastHit hit, dist, manager.ObstacleLayer))
            {
                Vector3 normalXZ = new Vector3(hit.normal.x, 0f, hit.normal.z).normalized;
                float factor = 1f - (hit.distance / dist);
                evasion += normalXZ * (maxSpeed * factor);
            }
        }

        return Vector3.ClampMagnitude(evasion, maxForce);
    }

    private Vector3 CalcularSeguimientoObjetivo()
    {
        if (objetivoEnemigo != null)
            return Seek(objetivoEnemigo.transform.position);

        if (player == null) return Vector3.zero;

        float distJugador = DistanciaXZ(transform.position, player.position);
        if (distJugador <= playerFollowStopRadius)
            return Vector3.ClampMagnitude(-velocity * 0.5f, maxForce);

        return Seek(player.position);
    }

    private Vector3 Seek(Vector3 target)
    {
        Vector3 offset = target - transform.position;
        offset.y = 0f;
        if (offset.sqrMagnitude < 0.001f) return Vector3.zero;

        Vector3 desired = offset.normalized * maxSpeed;
        return Vector3.ClampMagnitude(desired - velocity, maxForce);
    }

    private void ActualizarRotacion()
    {
        Vector3 lookDir = velocity;
        if (objetivoEnemigo != null && DistanciaXZ(transform.position, objetivoEnemigo.transform.position) <= attackRange * 1.2f)
            lookDir = objetivoEnemigo.transform.position - transform.position;

        lookDir.y = 0f;
        if (lookDir.sqrMagnitude > 0.01f)
            transform.rotation = Quaternion.LookRotation(lookDir);
    }

    private static float DistanciaXZ(Vector3 a, Vector3 b)
    {
        float dx = a.x - b.x;
        float dz = a.z - b.z;
        return Mathf.Sqrt(dx * dx + dz * dz);
    }
}

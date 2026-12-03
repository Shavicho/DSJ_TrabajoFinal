using UnityEngine;

/// <summary>
/// Habilidad de invocación de zombies uno a uno con límite configurable por cartas modificadoras.
/// </summary>
public class InvocarZombieSkill : HechizoBase
{
    [Header("Configuración de Invocación")]
    [SerializeField] private GameObject zombiePrefab;
    [SerializeField] private MinionFlockManager flockManager;
    [SerializeField] private LayerMask capaParedes;
    [SerializeField] private float vidaBase = 50f;
    [SerializeField] private float cooldownAtaqueBase = 1.0f;
    [SerializeField] private float cooldownAtaqueMinimo = 0.25f;
    [SerializeField] private float distanciaSpawn = 2.0f;
    [SerializeField] private float radioValidacionSpawn = 0.55f;
    [SerializeField] private int limiteBase = 5;
    [SerializeField] private int limiteMaximoAbsoluto = 10;

    public float VidaBase => vidaBase;
    public override AtributosCarta.TipoEfecto Efecto => AtributosCarta.TipoEfecto.InvocarZombie;

    protected override void Awake()
    {
        base.Awake();
        if (flockManager == null)
            flockManager = GetComponent<MinionFlockManager>();

        if (capaParedes.value == 0)
        {
            int paredesLayer = LayerMask.NameToLayer("Paredes");
            if (paredesLayer >= 0)
                capaParedes = 1 << paredesLayer;
        }
    }

    public override void Lanzar(float porcentajeDanoTotal, int proyectilesExtra)
    {
        Lanzar(porcentajeDanoTotal, proyectilesExtra, 0f, 0f);
    }

    public override void Lanzar(float porcentajeDanoTotal, int proyectilesExtra, float porcentajeVidaTotal, float velocidadAtaqueExtra)
    {
        if (zombiePrefab == null || flockManager == null)
        {
            Debug.LogWarning("[InvocarZombieSkill] Falta asignar zombiePrefab o MinionFlockManager.");
            return;
        }

        int limiteActual = Mathf.Clamp(limiteBase + proyectilesExtra, 1, limiteMaximoAbsoluto);
        while (flockManager.CantidadVivos >= limiteActual)
        {
            ZombieFlockUnit masAntiguo = flockManager.ObtenerZombieMasAntiguo();
            if (masAntiguo == null) break;

            MinionHealth saludAntigua = masAntiguo.GetComponent<MinionHealth>();
            if (saludAntigua != null)
            {
                saludAntigua.Die();
            }
            else
            {
                flockManager.DesregistrarZombie(masAntiguo);
                Destroy(masAntiguo.gameObject);
            }
        }

        Vector3 spawnPos = ObtenerPosicionSpawnValida();
        GameObject instancia = Instantiate(zombiePrefab, spawnPos, Quaternion.identity);

        AmuletoManager amuleto = AmuletoManager.Instance;
        float vidaExtraAmuleto = amuleto != null ? amuleto.PorcentajeVidaInvocacionesTotal : 0f;

        float vidaFinal = vidaBase * Mathf.Max(0f, 1f + (porcentajeVidaTotal + vidaExtraAmuleto) / 100f);
        float danoFinal = baseDamage * Mathf.Max(0f, 1f + porcentajeDanoTotal / 100f);
        float cooldownFinal = Mathf.Max(cooldownAtaqueMinimo, cooldownAtaqueBase - velocidadAtaqueExtra);

        MinionHealth health = instancia.GetComponent<MinionHealth>();
        if (health != null)
            health.Configurar(vidaFinal, flockManager);

        ZombieFlockUnit unit = instancia.GetComponent<ZombieFlockUnit>();
        if (unit != null)
            unit.Configurar(transform, flockManager, danoFinal, cooldownFinal);

        Vector3 dir = spawnPos - transform.position;
        dir.y = 0f;
        MirarHacia(dir);
    }

    private Vector3 ObtenerPosicionSpawnValida()
    {
        Vector3 puntoMouse = GetMouseWorldPoint();
        Vector3 dirBase = puntoMouse - transform.position;
        dirBase.y = 0f;
        if (dirBase.sqrMagnitude < 0.01f)
            dirBase = transform.forward;
        dirBase.Normalize();

        const int intentos = 8;
        for (int i = 0; i < intentos; i++)
        {
            float angulo = i * (360f / intentos);
            Vector3 dir = Quaternion.Euler(0f, angulo, 0f) * dirBase;
            Vector3 candidato = transform.position + dir * distanciaSpawn;
            candidato.y = transform.position.y;

            if (!Physics.CheckSphere(candidato + Vector3.up * 0.5f, radioValidacionSpawn, capaParedes))
                return candidato;
        }

        return transform.position;
    }
}

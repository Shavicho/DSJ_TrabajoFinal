using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Controlador del Jefe de arena (cada 5 pisos). Hereda de EnemyBase y ejecuta 3 ataques cíclicos
/// configurables desde el Inspector:
/// 1) Nova 360° de 14 bolas de fuego, 2) Pilares de Fuego en el suelo (BaseFire001 + ZonaFuegoTemporal),
/// 3) Invocar esbirros (máx. 6 vivos).
/// </summary>
public class BossController : EnemyBase
{
    public enum AtaqueJefe
    {
        NovaFuego = 0,
        PilaresFuego = 1,
        InvocarEsbirros = 2
    }

    [Header("Jefe - Identidad y Escalado")]
    [SerializeField] private string nombreJefe = "Señor de las Cenizas";
    [SerializeField] private float vidaBaseJefe = 450f;
    [SerializeField] private float danoBaseJefe = 18f;

    [Header("Jefe - Habilidades Activas")]
    [SerializeField] private bool habilitarNovaFuego = true;
    [SerializeField] private bool habilitarPilaresFuego = true;
    [SerializeField] private bool habilitarInvocarEsbirros = true;

    [Header("Jefe - Tiempos y Cooldowns")]
    [SerializeField] private float retrasoPrimerAtaque = 1.5f;
    [SerializeField] private float cooldownNovaFuego = 3.2f;
    [SerializeField] private float cooldownPilaresFuego = 3.5f;
    [SerializeField] private float cooldownInvocarEsbirros = 4.5f;
    [SerializeField] private float duracionPausaCasteo = 0.6f;

    [Header("Jefe - Ataque 1: Nova de Bolas de Fuego (360°)")]
    [SerializeField] private GameObject prefabBolaDeFuego;
    [SerializeField] private int cantidadProyectilesNova = 14;
    [SerializeField] private float multiplicadorDanoNova = 1.0f;
    [SerializeField] private float pausaAntesDeNova = 0.25f;
    [SerializeField] private float distanciaSpawnProyectil = 1.8f;
    [SerializeField] private float alturaSpawnProyectil = 1.1f;

    [Header("Jefe - Ataque 2: Pilares de Fuego")]
    [SerializeField] private GameObject prefabPilarFuego;
    [SerializeField] private int cantidadPilaresFuego = 5;
    [SerializeField] private float escalaPilarFuego = 2.4f;
    [SerializeField] private float radioPilarFuego = 3.8f;
    [SerializeField] private float radioPentagrama = 7.5f;
    [SerializeField] private bool incluirCentroPentagrama = false;
    [SerializeField] private float danoPorSegundoPilares = 22f;
    [SerializeField] private float duracionPilarFuego = 5.5f;

    [Header("Jefe - Ataque 3: Invocar Esbirros")]
    [SerializeField] private List<GameObject> prefabsEsbirros = new List<GameObject>();
    [SerializeField] private int esbirrosPorInvocacion = 3;
    [SerializeField] private int maxEsbirrosVivos = 6;
    [SerializeField] private float radioInvocacion = 3.2f;

    [Header("Jefe - Referencias")]
    [SerializeField] private Transform puntoDisparo;

    private readonly List<GameObject> esbirrosVivos = new List<GameObject>();
    private int indiceAtaqueActual = 0;
    private float proximoAtaqueTime = 0f;
    private bool ejecutandoNova = false;
    private float finPausaNova = 0f;
    private float finPausaCasteo = 0f;

    private float multVidaPiso = 1f;
    private float multDanoPiso = 1f;
    private float multVelocidadPiso = 1f;
    private int pisoEncuentro = 5;

    void Awake()
    {
        if (prefabPilarFuego == null)
        {
#if UNITY_EDITOR
            prefabPilarFuego = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/LiteFireEffect/Prafab/BaseFire001.prefab");
#endif
            if (prefabPilarFuego == null)
            {
                foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
                {
                    if (go != null && go.name == "BaseFire001")
                    {
                        prefabPilarFuego = go;
                        break;
                    }
                }
            }
        }
    }

    protected override void Start()
    {
        base.Start();
        detectionRadius = Mathf.Max(detectionRadius, 45f);
        loseRadius = Mathf.Max(loseRadius, 60f);
        currentState = State.SEEK;
        proximoAtaqueTime = Time.time + retrasoPrimerAtaque;
        AsegurarPrefabBolaFuego();
    }

    void AsegurarPrefabBolaFuego()
    {
        if (prefabBolaDeFuego == null)
        {
            FireballSkill fb = player != null ? player.GetComponentInChildren<FireballSkill>() : FindAnyObjectByType<FireballSkill>();
            if (fb != null) prefabBolaDeFuego = fb.ProjectilePrefab;
        }
    }

    public void ConfigurarParaPiso(int piso, float multVida, float multDano, float multVelocidad, List<GameObject> prefabsNivel)
    {
        pisoEncuentro = Mathf.Max(5, piso);
        int tierJefe = Mathf.Max(0, (pisoEncuentro / 5) - 1);
        float factorTierVida = 1f + tierJefe * 0.45f;
        float factorTierDano = 1f + tierJefe * 0.25f;

        multVidaPiso = Mathf.Max(0.1f, multVida) * factorTierVida;
        multDanoPiso = Mathf.Max(0.1f, multDano) * factorTierDano;
        multVelocidadPiso = Mathf.Max(0.5f, multVelocidad);

        damageAmount = danoBaseJefe * multDanoPiso;
        maxSpeed *= multVelocidadPiso;
        detectionRadius = Mathf.Max(detectionRadius, 45f);
        loseRadius = Mathf.Max(loseRadius, 60f);

        if ((prefabsEsbirros == null || prefabsEsbirros.Count == 0) && prefabsNivel != null)
        {
            prefabsEsbirros = new List<GameObject>();
            foreach (GameObject p in prefabsNivel)
            {
                if (p != null) prefabsEsbirros.Add(p);
            }
        }

        EnemyHealth health = GetComponent<EnemyHealth>();
        if (health != null)
        {
            health.EstablecerVidaMaxima(vidaBaseJefe * multVidaPiso);
            BossHealthBarUI barra = BossHealthBarUI.ObtenerOInstanciar();
            if (barra != null)
                barra.Mostrar($"{nombreJefe} — Piso {pisoEncuentro}", health.MaxHealth);
        }
    }

    bool EstaHabilidadHabilitada(AtaqueJefe ataque)
    {
        switch (ataque)
        {
            case AtaqueJefe.NovaFuego: return habilitarNovaFuego;
            case AtaqueJefe.PilaresFuego: return habilitarPilaresFuego;
            case AtaqueJefe.InvocarEsbirros: return habilitarInvocarEsbirros;
            default: return false;
        }
    }

    bool ObtenerSiguienteAtaqueHabilitado(out AtaqueJefe ataqueElegido)
    {
        for (int intento = 0; intento < 3; intento++)
        {
            AtaqueJefe candidato = (AtaqueJefe)((indiceAtaqueActual + intento) % 3);
            if (EstaHabilidadHabilitada(candidato))
            {
                indiceAtaqueActual = (int)candidato;
                ataqueElegido = candidato;
                return true;
            }
        }

        ataqueElegido = AtaqueJefe.NovaFuego;
        return false;
    }

    void AvanzarCicloAtaque()
    {
        for (int intento = 1; intento <= 3; intento++)
        {
            int siguiente = (indiceAtaqueActual + intento) % 3;
            if (EstaHabilidadHabilitada((AtaqueJefe)siguiente))
            {
                indiceAtaqueActual = siguiente;
                return;
            }
        }
        indiceAtaqueActual = (indiceAtaqueActual + 1) % 3;
    }

    protected override void RealizarAtaque(float distance)
    {
        if (ejecutandoNova)
        {
            if (Time.time >= finPausaNova)
            {
                ejecutandoNova = false;
                DispararNova360();
                proximoAtaqueTime = Time.time + cooldownNovaFuego;
                AvanzarCicloAtaque();
            }
            return;
        }

        if (distance > detectionRadius || Time.time < proximoAtaqueTime)
            return;

        if (!ObtenerSiguienteAtaqueHabilitado(out AtaqueJefe ataque))
            return;

        switch (ataque)
        {
            case AtaqueJefe.NovaFuego:
                AsegurarPrefabBolaFuego();
                ejecutandoNova = true;
                finPausaNova = Time.time + pausaAntesDeNova;
                finPausaCasteo = Time.time + duracionPausaCasteo;
                if (animator != null) animator.SetTrigger("Atacar");
                return;

            case AtaqueJefe.PilaresFuego:
                InvocarPilaresFuego();
                finPausaCasteo = Time.time + duracionPausaCasteo;
                proximoAtaqueTime = Time.time + cooldownPilaresFuego;
                AvanzarCicloAtaque();
                break;

            case AtaqueJefe.InvocarEsbirros:
                InvocarEsbirros();
                proximoAtaqueTime = Time.time + cooldownInvocarEsbirros;
                AvanzarCicloAtaque();
                break;
        }
    }

    protected override bool DebeDetenerseParaAtacar(float distance)
    {
        return ejecutandoNova || Time.time < finPausaCasteo;
    }

    void DispararNova360()
    {
        if (prefabBolaDeFuego == null) return;

        Vector3 centro = new Vector3(transform.position.x, transform.position.y + alturaSpawnProyectil, transform.position.z);
        int total = Mathf.Max(1, cantidadProyectilesNova);
        float pasoAngulo = 360f / total;
        float dano = damageAmount * multiplicadorDanoNova;

        for (int i = 0; i < total; i++)
        {
            float angulo = i * pasoAngulo;
            Vector3 dir = Quaternion.Euler(0f, angulo, 0f) * Vector3.forward;
            Vector3 origen = centro + dir * distanciaSpawnProyectil;
            GameObject proyObj = Instantiate(prefabBolaDeFuego, origen, Quaternion.LookRotation(dir));
            Projectile proy = proyObj.GetComponent<Projectile>();
            if (proy != null)
                proy.Init(dir, dano, isEnemy: true);
        }
    }

    void InvocarPilaresFuego()
    {
        Transform target = player != null ? player : objetivoActual;
        if (target == null) return;

        if (animator != null) animator.SetTrigger("Atacar");
        MirarAlObjetivo();

        int cantidad = Mathf.Max(1, cantidadPilaresFuego);
        Vector3 centroObjetivo = target.position;
        if (NavMesh.SamplePosition(centroObjetivo, out NavMeshHit hitCentro, 5f, NavMesh.AllAreas))
            centroObjetivo = hitCentro.position;
        else
            centroObjetivo = new Vector3(centroObjetivo.x, 0f, centroObjetivo.z);

        float danoEscalado = danoPorSegundoPilares * multDanoPiso;
        float anguloBase = Random.Range(0f, 360f);
        float pasoAngulo = 360f / cantidad;

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = anguloBase + pasoAngulo * i;
            Vector3 offset = Quaternion.Euler(0f, angulo, 0f) * Vector3.forward * radioPentagrama;
            InstanciarPilarEnPosicion(centroObjetivo + offset, danoEscalado, i + 1);
        }

        if (incluirCentroPentagrama)
            InstanciarPilarEnPosicion(centroObjetivo, danoEscalado, cantidad + 1);
    }

    void InstanciarPilarEnPosicion(Vector3 posPilar, float danoEscalado, int indice)
    {
        if (NavMesh.SamplePosition(posPilar, out NavMeshHit hit, 5f, NavMesh.AllAreas))
            posPilar = hit.position;
        else
            posPilar = new Vector3(posPilar.x, 0f, posPilar.z);

        GameObject pilarObj = prefabPilarFuego != null
            ? Instantiate(prefabPilarFuego, posPilar, Quaternion.identity)
            : new GameObject($"PilarFuego_{indice}");

        pilarObj.transform.position = posPilar;
        pilarObj.transform.localScale *= escalaPilarFuego;

        ZonaFuegoTemporal zona = pilarObj.GetComponent<ZonaFuegoTemporal>();
        if (zona == null)
            zona = pilarObj.AddComponent<ZonaFuegoTemporal>();

        zona.danoPorSegundo = danoEscalado;
        zona.radio = radioPilarFuego;
        zona.duracion = duracionPilarFuego;
    }

    void InvocarEsbirros()
    {
        esbirrosVivos.RemoveAll(e => e == null);

        if (prefabsEsbirros == null || prefabsEsbirros.Count == 0) return;

        int disponibles = Mathf.Max(0, maxEsbirrosVivos - esbirrosVivos.Count);
        int cantidad = Mathf.Min(esbirrosPorInvocacion, disponibles);
        if (cantidad <= 0) return;

        if (animator != null) animator.SetTrigger("Atacar");

        GeneradorNivel generador = FindAnyObjectByType<GeneradorNivel>();

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = (360f / cantidad) * i + Random.Range(-20f, 20f);
            Vector3 offset = Quaternion.Euler(0f, angulo, 0f) * Vector3.forward * radioInvocacion;
            Vector3 posSpawn = transform.position + offset;

            if (NavMesh.SamplePosition(posSpawn, out NavMeshHit hit, 4f, NavMesh.AllAreas))
                posSpawn = hit.position + Vector3.up * 0.25f;
            else
                posSpawn = transform.position;

            GameObject prefab = prefabsEsbirros[Random.Range(0, prefabsEsbirros.Count)];
            if (prefab == null) continue;

            GameObject esbirro = Instantiate(prefab, posSpawn, Quaternion.identity, transform.parent);
            esbirrosVivos.Add(esbirro);

            if (generador != null)
                generador.RegistrarEnemigo(esbirro);

            EnemyHealth eh = esbirro.GetComponent<EnemyHealth>();
            if (eh != null)
            {
                eh.AplicarMultiplicadorVida(multVidaPiso * 0.45f);
                eh.DesactivarLoot();
            }

            EnemyBase eb = esbirro.GetComponent<EnemyBase>();
            if (eb != null && player != null)
            {
                eb.Inicializar(player);
                eb.AplicarMultiplicadoresCombate(multDanoPiso * 0.65f, multVelocidadPiso);
                eb.currentState = State.SEEK;
            }
        }
    }
}

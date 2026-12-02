using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Controlador del Jefe de arena (cada 5 pisos). Hereda de EnemyBase y ejecuta 3 ataques cíclicos:
/// 1) Nova 360° de 14 bolas de fuego, 2) Ráfaga de 3 piroclastos en abanico, 3) Invocar esbirros (máx. 6 vivos).
/// </summary>
public class BossController : EnemyBase
{
    public enum AtaqueJefe
    {
        NovaFuego = 0,
        RafagaPiroclastos = 1,
        InvocarEsbirros = 2
    }

    [Header("Jefe - Identidad y Escalado")]
    [SerializeField] private string nombreJefe = "Señor de las Cenizas";
    [SerializeField] private float vidaBaseJefe = 450f;
    [SerializeField] private float danoBaseJefe = 18f;

    [Header("Jefe - Ataque 1: Nova de Bolas de Fuego (360°)")]
    [SerializeField] private GameObject prefabBolaDeFuego;
    [SerializeField] private int cantidadProyectilesNova = 14;
    [SerializeField] private float multiplicadorDanoNova = 1.0f;
    [SerializeField] private float pausaAntesDeNova = 0.25f;

    [Header("Jefe - Ataque 2: Ráfaga de Piroclastos")]
    [SerializeField] private GameObject prefabPiroclasto;
    [SerializeField] private int cantidadPiroclastos = 3;
    [SerializeField] private float anguloAbanicoPiroclasto = 28f;
    [SerializeField] private float radioPiroclasto = 2.4f;
    [SerializeField] private float tiempoVueloPiroclasto = 1.15f;
    [SerializeField] private float alturaLanzamientoPiroclasto = 1.1f;
    [SerializeField] private float multiplicadorDanoPiroclasto = 1.35f;

    [Header("Jefe - Ataque 3: Invocar Esbirros")]
    [SerializeField] private List<GameObject> prefabsEsbirros = new List<GameObject>();
    [SerializeField] private int esbirrosPorInvocacion = 3;
    [SerializeField] private int maxEsbirrosVivos = 6;
    [SerializeField] private float radioInvocacion = 3.2f;

    [Header("Jefe - Ciclo de Combate")]
    [SerializeField] private float cooldownEntreAtaques = 3.2f;
    [SerializeField] private float duracionPausaCasteo = 0.6f;
    [SerializeField] private float distanciaSpawnProyectil = 1.8f;
    [SerializeField] private float alturaSpawnProyectil = 1.1f;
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

    protected override void Start()
    {
        base.Start();
        detectionRadius = Mathf.Max(detectionRadius, 45f);
        loseRadius = Mathf.Max(loseRadius, 60f);
        currentState = State.SEEK;
        proximoAtaqueTime = Time.time + 1.5f;
        AsegurarPrefabsProyectiles();
    }

    void AsegurarPrefabsProyectiles()
    {
        if (prefabBolaDeFuego == null)
        {
            FireballSkill fb = player != null ? player.GetComponentInChildren<FireballSkill>() : FindAnyObjectByType<FireballSkill>();
            if (fb != null) prefabBolaDeFuego = fb.ProjectilePrefab;
        }

        if (prefabPiroclasto == null)
        {
            PiroclastoSkill piro = player != null ? player.GetComponentInChildren<PiroclastoSkill>() : FindAnyObjectByType<PiroclastoSkill>();
            if (piro != null) prefabPiroclasto = piro.PrefabProyectil;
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

    protected override void RealizarAtaque(float distance)
    {
        if (ejecutandoNova)
        {
            if (Time.time >= finPausaNova)
            {
                ejecutandoNova = false;
                DispararNova360();
                proximoAtaqueTime = Time.time + cooldownEntreAtaques;
                AvanzarCicloAtaque();
            }
            return;
        }

        if (distance > detectionRadius || Time.time < proximoAtaqueTime)
            return;

        AsegurarPrefabsProyectiles();

        AtaqueJefe ataque = (AtaqueJefe)indiceAtaqueActual;
        switch (ataque)
        {
            case AtaqueJefe.NovaFuego:
                ejecutandoNova = true;
                finPausaNova = Time.time + pausaAntesDeNova;
                finPausaCasteo = Time.time + duracionPausaCasteo;
                if (animator != null) animator.SetTrigger("Atacar");
                return;

            case AtaqueJefe.RafagaPiroclastos:
                LanzarRafagaPiroclastos();
                finPausaCasteo = Time.time + duracionPausaCasteo;
                proximoAtaqueTime = Time.time + cooldownEntreAtaques;
                AvanzarCicloAtaque();
                break;

            case AtaqueJefe.InvocarEsbirros:
                InvocarEsbirros();
                proximoAtaqueTime = Time.time + cooldownEntreAtaques;
                AvanzarCicloAtaque();
                break;
        }
    }

    protected override bool DebeDetenerseParaAtacar(float distance)
    {
        return ejecutandoNova || Time.time < finPausaCasteo;
    }

    void AvanzarCicloAtaque()
    {
        indiceAtaqueActual = (indiceAtaqueActual + 1) % 3;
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

    void LanzarRafagaPiroclastos()
    {
        if (prefabPiroclasto == null) return;

        Transform target = player != null ? player : objetivoActual;
        if (target == null) return;

        if (animator != null) animator.SetTrigger("Atacar");
        MirarAlObjetivo();

        Vector3 centro = new Vector3(transform.position.x, transform.position.y + alturaSpawnProyectil, transform.position.z);
        Vector3 dirHaciaObjetivo = target.position - transform.position;
        dirHaciaObjetivo.y = 0f;
        if (dirHaciaObjetivo.sqrMagnitude < 0.01f)
            dirHaciaObjetivo = transform.forward;
        dirHaciaObjetivo.Normalize();

        Vector3 destinoBase = target.position;
        Vector3 delta = destinoBase - centro;
        Vector3 deltaXZ = new Vector3(delta.x, 0f, delta.z);
        if (deltaXZ.sqrMagnitude < 0.25f)
            deltaXZ = dirHaciaObjetivo * 2f;

        int cantidad = Mathf.Max(1, cantidadPiroclastos);
        float paso = cantidad > 1 ? anguloAbanicoPiroclasto : 0f;
        float inicio = -paso * (cantidad - 1) * 0.5f;
        float tVuelo = Mathf.Max(0.45f, tiempoVueloPiroclasto);
        float dano = damageAmount * multiplicadorDanoPiroclasto;

        for (int i = 0; i < cantidad; i++)
        {
            float angulo = inicio + paso * i;
            Vector3 dirProy = Quaternion.Euler(0f, angulo, 0f) * dirHaciaObjetivo;
            Vector3 origen = centro + dirProy * distanciaSpawnProyectil;

            Vector3 deltaRotadoXZ = Quaternion.Euler(0f, angulo, 0f) * deltaXZ;
            Vector3 destino = new Vector3(centro.x + deltaRotadoXZ.x, 0f, centro.z + deltaRotadoXZ.z);

            if (NavMesh.SamplePosition(destino, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                destino.y = hit.position.y;

            Vector3 desplazamiento = destino - origen;
            float vx = desplazamiento.x / tVuelo;
            float vz = desplazamiento.z / tVuelo;
            float vy = (desplazamiento.y + 0.5f * PiroclastoProyectil.Gravedad * tVuelo * tVuelo) / tVuelo;
            Vector3 velInicial = new Vector3(vx, vy, vz);

            GameObject obj = Instantiate(prefabPiroclasto, origen, Quaternion.LookRotation(velInicial));
            PiroclastoProyectil proy = obj.GetComponent<PiroclastoProyectil>();
            if (proy != null)
                proy.Init(origen, velInicial, destino.y, dano, radioPiroclasto, critico: false, esEnemigo: true);
        }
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

using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Hechizo canalizado de Hielo en área: invoca una tormenta glacial en el cursor
/// que escala con modificadores de Área y aplica daño periódico mientras se mantiene la tecla.
/// </summary>
public class HieloCanalizadoSkill : HechizoBase
{
    [Header("Tormenta Glacial")]
    [SerializeField] private GameObject iceEffectPrefab;
    [SerializeField] private float radioDano = 2.8f;
    [SerializeField] private float alcanceMaximo = 12f;
    [SerializeField] private float intervaloTick = 0.25f;
    [SerializeField] private float manaPorSegundo = 14f;

    public override AtributosCarta.TipoEfecto Efecto => AtributosCarta.TipoEfecto.TormentaHielo;
    public override bool EsCanalizado => true;

    public override float ObtenerCosteManaCanalizacionPorSegundo() => manaPorSegundo;

    private ClickToMove clickToMove;
    private GameObject instanciaEfecto;
    private Vector3 escalaOriginalEfecto = Vector3.one;
    private float proximoTick;
    private readonly HashSet<EnemyHealth> enemigosGolpeados = new HashSet<EnemyHealth>();

    protected override void Awake()
    {
        base.Awake();
        clickToMove = GetComponent<ClickToMove>();
        if (baseDamage <= 0f) baseDamage = 12f;
    }

    void OnDisable()
    {
        CancelarCanalizacion();
    }

    public override void Lanzar(float porcentajeDanoTotal, int proyectilesExtra)
    {
        Lanzar(porcentajeDanoTotal, proyectilesExtra, 0f, 0f, 0f);
    }

    public override void Lanzar(
        float porcentajeDanoTotal,
        int proyectilesExtra,
        float porcentajeVidaTotal,
        float velocidadAtaqueExtra,
        float porcentajeAreaTotal)
    {
        Vector3 puntoObjetivo = ObtenerPuntoObjetivoLimitado();

        Vector3 dirMirar = puntoObjetivo - transform.position;
        dirMirar.y = 0f;
        MirarHacia(dirMirar);

        if (clickToMove != null)
        {
            clickToMove.DetenerPorCasteo();
        }

        float factorArea = Mathf.Max(0.4f, 1f + porcentajeAreaTotal / 100f);
        float radioEfectivo = radioDano * factorArea;

        ActualizarEfectoVisual(puntoObjetivo, factorArea);

        if (Time.time >= proximoTick)
        {
            proximoTick = Time.time + Mathf.Max(0.05f, intervaloTick);
            AplicarDanoEnArea(puntoObjetivo, radioEfectivo, porcentajeDanoTotal);
        }
    }

    public override void CancelarCanalizacion()
    {
        if (instanciaEfecto != null)
        {
            Destroy(instanciaEfecto);
            instanciaEfecto = null;
        }
        proximoTick = 0f;
    }

    private Vector3 ObtenerPuntoObjetivoLimitado()
    {
        Vector3 punto = GetMouseWorldPoint();
        Vector3 delta = punto - transform.position;
        delta.y = 0f;

        if (delta.sqrMagnitude > alcanceMaximo * alcanceMaximo)
        {
            Vector3 dir = delta.normalized;
            punto = new Vector3(
                transform.position.x + dir.x * alcanceMaximo,
                punto.y,
                transform.position.z + dir.z * alcanceMaximo);
        }

        return punto;
    }

    private void ActualizarEfectoVisual(Vector3 posicion, float factorArea)
    {
        if (iceEffectPrefab == null) return;

        if (instanciaEfecto == null)
        {
            instanciaEfecto = Instantiate(iceEffectPrefab, posicion, Quaternion.identity);
            escalaOriginalEfecto = instanciaEfecto.transform.localScale;

            ParticleSystem[] sistemas = instanciaEfecto.GetComponentsInChildren<ParticleSystem>(true);
            foreach (ParticleSystem ps in sistemas)
            {
                if (ps == null) continue;
                ParticleSystem.MainModule main = ps.main;
                main.loop = true;
                if (!ps.isPlaying)
                {
                    ps.Play();
                }
            }
        }
        else
        {
            instanciaEfecto.transform.position = posicion;
        }

        instanciaEfecto.transform.localScale = escalaOriginalEfecto * factorArea;
    }

    private void AplicarDanoEnArea(Vector3 centro, float radio, float porcentajeDanoTotal)
    {
        enemigosGolpeados.Clear();
        Collider[] colisiones = Physics.OverlapSphere(centro, radio, ~0, QueryTriggerInteraction.Ignore);

        foreach (Collider col in colisiones)
        {
            if (col == null) continue;
            EnemyHealth enemy = col.GetComponentInParent<EnemyHealth>();
            if (enemy == null || enemigosGolpeados.Contains(enemy)) continue;

            enemigosGolpeados.Add(enemy);
            float dano = CalcularDanoConCritico(porcentajeDanoTotal, out _);
            enemy.TakeDamage(dano);
            AplicarRoboVidaHechizo(dano, playerStats);
        }
    }
}

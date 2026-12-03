using UnityEngine;
using UnityEngine.AI;

public class PiroclastoSkill : HechizoBase
{
    [Header("Piroclasto")]
    [SerializeField] private GameObject prefabProyectil;      // opcional: si lo dejas vacío, se crea una esfera por código
    [SerializeField] private float radioDano = 3f;
    [SerializeField] private float alcanceMaximo = 14f;
    [SerializeField] private float tiempoVuelo = 1.2f;        // tiempo de vuelo al alcance máximo
    [SerializeField] private float tiempoVueloMin = 0.6f;     // tiempo de vuelo en tiros cortos
    [SerializeField] private float alturaLanzamiento = 1.5f;  // altura desde donde sale
    [SerializeField] private float dispersionFragmentos = 3f; // con "proyectiles extra", dispersión alrededor del objetivo
    [SerializeField] private LayerMask capaParedes;           // layer "Paredes" (opcional)

    public GameObject PrefabProyectil => prefabProyectil;
    public override AtributosCarta.TipoEfecto Efecto => AtributosCarta.TipoEfecto.Piroclasto;

    // Valores por defecto al agregar el componente en el editor
    void Reset()
    {
        baseDamage = 30f;
        manaCost = 25f;
        cooldown = 1.5f;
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
        float danoFinal = CalcularDanoConCritico(porcentajeDanoTotal, out bool esCritico);
        int total = 1 + proyectilesExtra;
        float radioEfectivo = radioDano * Mathf.Max(0.4f, 1f + porcentajeAreaTotal / 100f);

        Vector3 origen = transform.position + Vector3.up * alturaLanzamiento;
        Vector3 objetivo = ValidarObjetivo(GetMouseWorldPoint());

        Vector3 dirPlano = objetivo - transform.position;
        dirPlano.y = 0f;
        if (dirPlano.sqrMagnitude > 0.01f) MirarHacia(dirPlano.normalized);

        for (int i = 0; i < total; i++)
        {
            Vector3 destino = objetivo;

            // El primer fragmento cae en el objetivo; los demás, dispersos alrededor
            if (i > 0)
            {
                Vector2 desp = Random.insideUnitCircle * dispersionFragmentos;
                destino = AjustarASuelo(new Vector3(objetivo.x + desp.x, objetivo.y, objetivo.z + desp.y));
            }

            LanzarFragmento(origen, destino, danoFinal, radioEfectivo, esCritico);
        }
    }

    // Limita el alcance y evita que el punto quede detrás de una pared
    Vector3 ValidarObjetivo(Vector3 punto)
    {
        float y = punto.y;

        // 1. Alcance máximo
        Vector3 plano = punto - transform.position;
        plano.y = 0f;
        if (plano.magnitude > alcanceMaximo)
        {
            punto = transform.position + plano.normalized * alcanceMaximo;
            punto.y = y;
        }
        punto = AjustarASuelo(punto);

        // 2. Raycast: si hay una pared entre tú y el punto, cae justo antes de la pared
        if (capaParedes.value != 0)
        {
            Vector3 desde = transform.position + Vector3.up * 1f;
            Vector3 haciaPunto = (punto + Vector3.up * 1f) - desde;
            float dist = haciaPunto.magnitude;

            if (dist > 0.01f && Physics.Raycast(desde, haciaPunto / dist, out RaycastHit hit, dist, capaParedes))
            {
                Vector3 antes = hit.point - (haciaPunto / dist) * 1.5f;
                punto = AjustarASuelo(new Vector3(antes.x, punto.y, antes.z));
            }
        }
        return punto;
    }

    // Busca el punto de suelo transitable más cercano (evita caer dentro de una pared)
    Vector3 AjustarASuelo(Vector3 punto)
    {
        if (NavMesh.SamplePosition(punto, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            return hit.position;
        return punto;
    }

    void LanzarFragmento(Vector3 origen, Vector3 destino, float dano, float radioEfectivo, bool esCritico)
    {
        // El tiempo de vuelo crece con la distancia: tiros cortos rápidos, largos más lentos
        Vector3 d = destino - origen;
        d.y = 0f;
        float T = Mathf.Lerp(tiempoVueloMin, tiempoVuelo, Mathf.Clamp01(d.magnitude / alcanceMaximo));

        // Ecuación de trayectoria:  destino = origen + u*T + g*T²/2
        // Despejando la velocidad inicial:  u = (destino - origen - g*T²/2) / T
        Vector3 g = new Vector3(0f, -PiroclastoProyectil.Gravedad, 0f);
        Vector3 u = (destino - origen - g * (T * T / 2f)) / T;

        GameObject obj = CrearVisual(origen);
        PiroclastoProyectil proyectil = obj.GetComponent<PiroclastoProyectil>();
        proyectil.Init(origen, u, destino.y, dano, radioEfectivo, esCritico);
    }

    GameObject CrearVisual(Vector3 posicion)
    {
        GameObject obj;

        if (prefabProyectil != null)
        {
            obj = Instantiate(prefabProyectil, posicion, Quaternion.identity);
        }
        else
        {
            // Sin prefab: una esfera naranja creada por código
            obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.transform.position = posicion;
            obj.transform.localScale = Vector3.one * 0.6f;

            Collider col = obj.GetComponent<Collider>();
            if (col != null) Destroy(col);

            obj.GetComponent<Renderer>().material.color = new Color(1f, 0.45f, 0.1f);
        }

        obj.name = "Piroclasto";
        if (obj.GetComponent<PiroclastoProyectil>() == null)
            obj.AddComponent<PiroclastoProyectil>();

        return obj;
    }
}
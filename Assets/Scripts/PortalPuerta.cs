using UnityEngine;
using UnityEngine.EventSystems;

public enum TipoModificadorPuerta
{
    MasVida,
    MasDano,
    MasEnemigos,
    MasVelocidad
}

public class PortalPuerta : MonoBehaviour
{
    [Header("Configuración del Modificador")]
    public TipoModificadorPuerta tipoModificador;
    public string tituloModificador = "Piso Estándar";
    [TextArea] public string descripcionModificador = "Sin modificadores adicionales.";

    [Header("Multiplicadores Temporales (solo este piso)")]
    public float multVidaTemp = 1f;
    public float multDanoTemp = 1f;
    public float multCantidadTemp = 1f;
    public float multVelocidadTemp = 1f;

    [Header("Visual e Interacción")]
    public Color colorBrillo = new Color(0.2f, 0.8f, 1f, 1f);
    public float distanciaMaximaClick = 4f;
    [SerializeField] private Light luzPuerta;

    private GeneradorNivel generador;
    private Transform jugadorTransform;
    private bool jugadorDentro;

    private void Awake()
    {
        AsegurarColliderTrigger();
    }

    private void Start()
    {
        if (generador == null)
            generador = FindAnyObjectByType<GeneradorNivel>();

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
            jugadorTransform = playerObj.transform;

        AplicarVisualBrillante();
    }

    private void Update()
    {
        if (GameInputState.IsUIOpen || PauseMenuController.IsPaused)
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Camera cam = Camera.main;
            if (cam == null) return;

            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, ~0, QueryTriggerInteraction.Collide))
            {
                if (hit.transform == transform || hit.transform.IsChildOf(transform))
                {
                    Transform targetJugador = ObtenerJugador();
                    if (targetJugador != null &&
                        Vector3.Distance(transform.position, targetJugador.position) <= distanciaMaximaClick)
                    {
                        AbrirConfirmacion();
                    }
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (jugadorDentro) return;
        if (!other.CompareTag("Player")) return;

        jugadorDentro = true;
        if (GameInputState.IsUIOpen || PauseMenuController.IsPaused)
            return;

        AbrirConfirmacion();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            jugadorDentro = false;
    }

    public void Configurar(TipoModificadorPuerta tipo, GeneradorNivel gen)
    {
        tipoModificador = tipo;
        generador = gen;

        multVidaTemp = 1f;
        multDanoTemp = 1f;
        multCantidadTemp = 1f;
        multVelocidadTemp = 1f;

        int pct;
        switch (tipo)
        {
            case TipoModificadorPuerta.MasVida:
                pct = SortearMultiploDe5(25, 71, 25, 70);
                tituloModificador = $"Bastión Reforzado (+{pct}% Vida)";
                descripcionModificador = $"+{pct}% Vida a los enemigos (solo este piso)";
                multVidaTemp = 1f + pct / 100f;
                colorBrillo = new Color(0.2f, 0.95f, 0.45f, 1f);
                break;

            case TipoModificadorPuerta.MasDano:
                pct = SortearMultiploDe5(20, 56, 20, 55);
                tituloModificador = $"Furia Carmesí (+{pct}% Daño)";
                descripcionModificador = $"+{pct}% Daño de enemigos (solo este piso)";
                multDanoTemp = 1f + pct / 100f;
                colorBrillo = new Color(1f, 0.25f, 0.2f, 1f);
                break;

            case TipoModificadorPuerta.MasEnemigos:
                pct = SortearMultiploDe5(25, 66, 25, 65);
                tituloModificador = $"Horda Desatada (+{pct}% Enemigos)";
                descripcionModificador = $"+{pct}% Cantidad de enemigos (solo este piso)";
                multCantidadTemp = 1f + pct / 100f;
                colorBrillo = new Color(0.75f, 0.3f, 1f, 1f);
                break;

            case TipoModificadorPuerta.MasVelocidad:
                pct = SortearMultiploDe5(15, 41, 15, 40);
                tituloModificador = $"Viento Frenético (+{pct}% Velocidad)";
                descripcionModificador = $"+{pct}% Velocidad de enemigos (solo este piso)";
                multVelocidadTemp = 1f + pct / 100f;
                colorBrillo = new Color(0.2f, 0.8f, 1f, 1f);
                break;
        }

        AsegurarVisualBasico();
        AplicarVisualBrillante();
    }

    private int SortearMultiploDe5(int minRange, int maxExclusive, int minClamp, int maxClamp)
    {
        int raw = Random.Range(minRange, maxExclusive);
        int redondeado = Mathf.RoundToInt(raw / 5f) * 5;
        return Mathf.Clamp(redondeado, minClamp, maxClamp);
    }

    private void AbrirConfirmacion()
    {
        if (generador == null)
            generador = FindAnyObjectByType<GeneradorNivel>();

        PortalConfirmUI ui = PortalConfirmUI.ObtenerOInstanciar();
        if (ui != null && generador != null)
            ui.Mostrar(this, generador);
    }

    private Transform ObtenerJugador()
    {
        if (jugadorTransform == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
                jugadorTransform = playerObj.transform;
        }
        return jugadorTransform;
    }

    private void AsegurarColliderTrigger()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            BoxCollider box = gameObject.AddComponent<BoxCollider>();
            box.center = new Vector3(0f, 1.35f, 0f);
            box.size = new Vector3(1.8f, 2.7f, 1.4f);
            col = box;
        }
        col.isTrigger = true;
    }

    private void AsegurarVisualBasico()
    {
        if (GetComponentInChildren<Renderer>() != null)
            return;

        GameObject marco = GameObject.CreatePrimitive(PrimitiveType.Cube);
        marco.name = "PortalCuerpo";
        marco.transform.SetParent(transform, false);
        marco.transform.localPosition = new Vector3(0f, 1.35f, 0f);
        marco.transform.localScale = new Vector3(1.4f, 2.7f, 0.35f);

        Collider colHijo = marco.GetComponent<Collider>();
        if (colHijo != null)
            Destroy(colHijo);
    }

    private void AplicarVisualBrillante()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in renderers)
        {
            Material mat = rend.material;
            if (mat == null) continue;

            if (mat.HasProperty("_BaseColor"))
                mat.SetColor("_BaseColor", colorBrillo);
            if (mat.HasProperty("_Color"))
                mat.SetColor("_Color", colorBrillo);

            if (mat.HasProperty("_EmissionColor"))
            {
                mat.EnableKeyword("_EMISSION");
                mat.SetColor("_EmissionColor", colorBrillo * 2.5f);
            }
        }

        if (luzPuerta == null)
            luzPuerta = GetComponentInChildren<Light>();

        if (luzPuerta == null)
        {
            GameObject luzObj = new GameObject("LuzPortal");
            luzObj.transform.SetParent(transform, false);
            luzObj.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            luzPuerta = luzObj.AddComponent<Light>();
            luzPuerta.type = LightType.Point;
        }

        luzPuerta.color = colorBrillo;
        luzPuerta.intensity = 3.5f;
        luzPuerta.range = 7f;
    }
}

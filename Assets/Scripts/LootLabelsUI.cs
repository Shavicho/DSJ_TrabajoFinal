using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class LootLabelsUI : MonoBehaviour
{
    public static LootLabelsUI Instance { get; private set; }

    [Header("Configuración de Placas")]
    [SerializeField] private float distanciaRecogidaDirecta = 3.5f;
    [SerializeField] private float alturaPlacaMundo = 1.1f;
    [SerializeField] private float alturaPlacaUI = 30f;
    [SerializeField] private float separacionVerticalUI = 4f;
    [SerializeField] private Color colorFondoPlaca = new Color(0.06f, 0.06f, 0.09f, 0.88f);

    private class PlacaPoolItem
    {
        public GameObject root;
        public RectTransform rect;
        public Button boton;
        public Image fondo;
        public Outline borde;
        public TextMeshProUGUI texto;
        public LootDrop drop;
        public float anchoEstimado;
    }

    private struct EntradaVisible
    {
        public PlacaPoolItem placa;
        public Vector2 posLocal;
    }

    private readonly List<LootDrop> dropsActivos = new List<LootDrop>();
    private readonly Dictionary<LootDrop, PlacaPoolItem> placasPorDrop = new Dictionary<LootDrop, PlacaPoolItem>();
    private readonly Stack<PlacaPoolItem> poolLibre = new Stack<PlacaPoolItem>();
    private readonly List<EntradaVisible> visiblesBuffer = new List<EntradaVisible>();

    private Canvas canvasPrincipal;
    private RectTransform contenedorPlacas;
    private Transform playerTransform;
    private ClickToMove playerClickToMove;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        InicializarContenedor();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public static LootLabelsUI ObtenerOInstanciar()
    {
        if (Instance != null) return Instance;

        LootLabelsUI existente = FindAnyObjectByType<LootLabelsUI>(FindObjectsInactive.Include);
        if (existente != null)
        {
            Instance = existente;
            existente.InicializarContenedor();
            return existente;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return null;

        LootLabelsUI creado = canvas.gameObject.AddComponent<LootLabelsUI>();
        return creado;
    }

    public void Registrar(LootDrop drop)
    {
        if (drop == null) return;
        InicializarContenedor();

        if (!dropsActivos.Contains(drop))
        {
            dropsActivos.Add(drop);
        }

        if (!placasPorDrop.ContainsKey(drop))
        {
            PlacaPoolItem placa = ObtenerPlacaDelPool();
            ConfigurarPlaca(placa, drop);
            placasPorDrop[drop] = placa;
        }
    }

    public void ActualizarPlaca(LootDrop drop)
    {
        if (drop == null) return;

        if (placasPorDrop.TryGetValue(drop, out PlacaPoolItem placa))
        {
            ConfigurarPlaca(placa, drop);
        }
        else
        {
            Registrar(drop);
        }
    }

    public void Desregistrar(LootDrop drop)
    {
        if (drop == null) return;

        dropsActivos.Remove(drop);

        if (placasPorDrop.TryGetValue(drop, out PlacaPoolItem placa))
        {
            placasPorDrop.Remove(drop);
            DevolverPlacaAlPool(placa);
        }
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null || contenedorPlacas == null) return;

        visiblesBuffer.Clear();
        Camera camUI = canvasPrincipal != null && canvasPrincipal.renderMode != RenderMode.ScreenSpaceOverlay
            ? canvasPrincipal.worldCamera
            : null;

        for (int i = dropsActivos.Count - 1; i >= 0; i--)
        {
            LootDrop drop = dropsActivos[i];
            if (drop == null)
            {
                dropsActivos.RemoveAt(i);
                continue;
            }

            if (!placasPorDrop.TryGetValue(drop, out PlacaPoolItem placa))
            {
                continue;
            }

            string textoEsperado = drop.ObtenerTextoPlaca();
            if (string.IsNullOrEmpty(placa.texto.text) || !string.Equals(placa.texto.text, textoEsperado, System.StringComparison.Ordinal))
            {
                ConfigurarPlaca(placa, drop);
            }

            Vector3 worldPos = drop.transform.position + Vector3.up * alturaPlacaMundo;
            Vector3 screenPos = cam.WorldToScreenPoint(worldPos);

            if (screenPos.z <= 0f)
            {
                if (placa.root.activeSelf) placa.root.SetActive(false);
                continue;
            }

            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                contenedorPlacas,
                new Vector2(screenPos.x, screenPos.y),
                camUI,
                out Vector2 localPos))
            {
                if (placa.root.activeSelf) placa.root.SetActive(false);
                continue;
            }

            if (!placa.root.activeSelf) placa.root.SetActive(true);

            visiblesBuffer.Add(new EntradaVisible
            {
                placa = placa,
                posLocal = localPos
            });
        }

        if (visiblesBuffer.Count == 0) return;

        // Ordenar de abajo hacia arriba para apilar placas superpuestas estilo Path of Exile
        visiblesBuffer.Sort((a, b) => a.posLocal.y.CompareTo(b.posLocal.y));

        for (int i = 0; i < visiblesBuffer.Count; i++)
        {
            EntradaVisible actual = visiblesBuffer[i];
            bool ajustado;
            int guard = 0;

            do
            {
                ajustado = false;
                for (int j = 0; j < i; j++)
                {
                    EntradaVisible previa = visiblesBuffer[j];
                    float anchoCombinado = (actual.placa.anchoEstimado + previa.placa.anchoEstimado) * 0.5f + 6f;

                    if (Mathf.Abs(actual.posLocal.x - previa.posLocal.x) < anchoCombinado &&
                        Mathf.Abs(actual.posLocal.y - previa.posLocal.y) < alturaPlacaUI + separacionVerticalUI)
                    {
                        actual.posLocal.y = previa.posLocal.y + alturaPlacaUI + separacionVerticalUI;
                        ajustado = true;
                    }
                }
                guard++;
            } while (ajustado && guard < 16);

            visiblesBuffer[i] = actual;
            actual.placa.rect.anchoredPosition = actual.posLocal;
        }
    }

    private void InicializarContenedor()
    {
        if (contenedorPlacas != null) return;

        canvasPrincipal = GetComponentInParent<Canvas>();
        if (canvasPrincipal == null)
        {
            canvasPrincipal = GetComponent<Canvas>();
        }
        if (canvasPrincipal == null)
        {
            canvasPrincipal = FindAnyObjectByType<Canvas>();
        }
        if (canvasPrincipal == null) return;

        Transform existente = canvasPrincipal.transform.Find("ContenedorLootLabels");
        if (existente != null)
        {
            contenedorPlacas = existente.GetComponent<RectTransform>();
            return;
        }

        GameObject contGO = new GameObject("ContenedorLootLabels", typeof(RectTransform));
        contGO.layer = canvasPrincipal.gameObject.layer;
        contGO.transform.SetParent(canvasPrincipal.transform, false);
        contGO.transform.SetAsFirstSibling();

        contenedorPlacas = contGO.GetComponent<RectTransform>();
        contenedorPlacas.anchorMin = Vector2.zero;
        contenedorPlacas.anchorMax = Vector2.one;
        contenedorPlacas.offsetMin = Vector2.zero;
        contenedorPlacas.offsetMax = Vector2.zero;
    }

    private PlacaPoolItem ObtenerPlacaDelPool()
    {
        if (poolLibre.Count > 0)
        {
            return poolLibre.Pop();
        }

        GameObject go = new GameObject(
            "LootLabel",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(Image),
            typeof(Outline),
            typeof(Button));

        if (contenedorPlacas != null)
        {
            go.layer = contenedorPlacas.gameObject.layer;
            go.transform.SetParent(contenedorPlacas, false);
        }

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(150f, alturaPlacaUI);

        Image fondo = go.GetComponent<Image>();
        fondo.color = colorFondoPlaca;
        fondo.raycastTarget = true;

        Outline borde = go.GetComponent<Outline>();
        borde.effectDistance = new Vector2(1.5f, -1.5f);
        borde.useGraphicAlpha = false;

        Button boton = go.GetComponent<Button>();
        boton.targetGraphic = fondo;

        GameObject textGO = new GameObject("Texto", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textGO.layer = go.layer;
        textGO.transform.SetParent(go.transform, false);

        RectTransform textRT = textGO.GetComponent<RectTransform>();
        textRT.anchorMin = Vector2.zero;
        textRT.anchorMax = Vector2.one;
        textRT.offsetMin = new Vector2(10f, 2f);
        textRT.offsetMax = new Vector2(-10f, -2f);

        TextMeshProUGUI tmp = textGO.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = 14f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.raycastTarget = false;

        PlacaPoolItem item = new PlacaPoolItem
        {
            root = go,
            rect = rt,
            boton = boton,
            fondo = fondo,
            borde = borde,
            texto = tmp
        };

        boton.onClick.AddListener(() => AlHacerClickEnPlaca(item.drop));
        return item;
    }

    private void ConfigurarPlaca(PlacaPoolItem placa, LootDrop drop)
    {
        placa.drop = drop;

        string titulo = drop.ObtenerTextoPlaca();
        Color colorPlaca = drop.ObtenerColorPlaca();

        placa.texto.text = titulo;
        placa.texto.color = colorPlaca;
        placa.borde.effectColor = colorPlaca;
        placa.fondo.color = colorFondoPlaca;

        float ancho = Mathf.Clamp(titulo.Length * 9.2f + 28f, 110f, 300f);
        placa.anchoEstimado = ancho;
        placa.rect.sizeDelta = new Vector2(ancho, alturaPlacaUI);
        placa.root.SetActive(!string.IsNullOrEmpty(titulo));
    }

    private void DevolverPlacaAlPool(PlacaPoolItem placa)
    {
        if (placa == null) return;
        placa.drop = null;
        if (placa.root != null)
        {
            placa.root.SetActive(false);
        }
        poolLibre.Push(placa);
    }

    private void AlHacerClickEnPlaca(LootDrop drop)
    {
        if (drop == null) return;
        if (GameInputState.IsUIOpen || PauseMenuController.IsPaused) return;

        if (!AsegurarReferenciasJugador()) return;

        float distancia = Vector3.Distance(playerTransform.position, drop.transform.position);
        if (distancia < distanciaRecogidaDirecta)
        {
            drop.Recoger();
            return;
        }

        if (playerClickToMove != null)
        {
            playerClickToMove.MoverA(drop.transform.position);
            return;
        }

        NavMeshAgent agent = playerTransform.GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(drop.transform.position);
        }
    }

    private bool AsegurarReferenciasJugador()
    {
        if (playerTransform == null)
        {
            GameObject playerGO = GameObject.FindGameObjectWithTag("Player");
            if (playerGO != null)
            {
                playerTransform = playerGO.transform;
                playerClickToMove = playerGO.GetComponent<ClickToMove>();
            }
        }
        else if (playerClickToMove == null)
        {
            playerClickToMove = playerTransform.GetComponent<ClickToMove>();
        }

        return playerTransform != null;
    }
}

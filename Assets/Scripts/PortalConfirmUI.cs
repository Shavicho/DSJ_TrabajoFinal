using UnityEngine;
using UnityEngine.UI;

public class PortalConfirmUI : MonoBehaviour
{
    public static PortalConfirmUI Instance { get; private set; }

    [Header("Referencias UI (opcionales, se crean automáticamente si faltan)")]
    [SerializeField] private GameObject panelModal;
    [SerializeField] private Text textoTitulo;
    [SerializeField] private Text textoEscaladoPermanente;
    [SerializeField] private Text textoModificadorTemporal;
    [SerializeField] private Button botonEntrar;
    [SerializeField] private Button botonCancelar;
    [SerializeField] private Text textoHudPiso;

    private PortalPuerta puertaActual;
    private GeneradorNivel generadorActual;
    private Font fuenteUI;

    public static PortalConfirmUI ObtenerOInstanciar()
    {
        if (Instance != null)
            return Instance;

        PortalConfirmUI existente = FindAnyObjectByType<PortalConfirmUI>();
        if (existente != null)
        {
            Instance = existente;
            existente.InicializarSiEsNecesario();
            return Instance;
        }

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("Canvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();
        }

        PortalConfirmUI nuevo = canvas.gameObject.AddComponent<PortalConfirmUI>();
        Instance = nuevo;
        nuevo.InicializarSiEsNecesario();
        return Instance;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        InicializarSiEsNecesario();
    }

    private void Update()
    {
        if (panelModal != null && panelModal.activeSelf && PauseMenuController.IsPaused)
        {
            panelModal.SetActive(false);
        }
    }

    public void Mostrar(PortalPuerta puerta, GeneradorNivel generador)
    {
        InicializarSiEsNecesario();
        puertaActual = puerta;
        generadorActual = generador;

        int siguientePiso = generador != null ? generador.pisoActual + 1 : 2;
        if (textoTitulo != null)
            textoTitulo.text = $"Avanzar al Piso {siguientePiso}";

        if (textoEscaladoPermanente != null && generador != null)
        {
            int pctVidaAcumulado = Mathf.RoundToInt(((generador.MultVidaBaseAcumulado + generador.ProxIncrementoVidaBase) - 1f) * 100f);
            int pctDanoAcumulado = Mathf.RoundToInt(((generador.MultDanoBaseAcumulado + generador.ProxIncrementoDanoBase) - 1f) * 100f);
            int incVida = Mathf.RoundToInt(generador.ProxIncrementoVidaBase * 100f);
            int incDano = Mathf.RoundToInt(generador.ProxIncrementoDanoBase * 100f);

            textoEscaladoPermanente.text =
                $"Escalado permanente al Piso {siguientePiso}:\n" +
                $"+{pctVidaAcumulado}% Vida y +{pctDanoAcumulado}% Daño base acumulados (+{incVida}% Vida y +{incDano}% Daño en este salto).";
        }

        if (textoModificadorTemporal != null && puerta != null)
        {
            string hexColor = ColorUtility.ToHtmlStringRGB(puerta.colorBrillo);
            textoModificadorTemporal.text =
                $"<color=#{hexColor}><b>{puerta.tituloModificador}</b></color>\n" +
                $"{puerta.descripcionModificador}\n" +
                $"<i>(Modificador temporal: solo aplica a este piso)</i>";
        }

        if (panelModal != null)
            panelModal.SetActive(true);

        GameInputState.IsUIOpen = true;
    }

    public void Cerrar()
    {
        if (panelModal != null)
            panelModal.SetActive(false);

        puertaActual = null;
        if (!PauseMenuController.IsPaused)
            GameInputState.IsUIOpen = false;
    }

    public void ActualizarTextoPiso(int piso)
    {
        InicializarSiEsNecesario();
        if (textoHudPiso != null)
            textoHudPiso.text = $"Piso {piso}";
    }

    private void AlConfirmarEntrar()
    {
        PortalPuerta puerta = puertaActual;
        GeneradorNivel gen = generadorActual;

        Cerrar();

        if (gen != null && puerta != null)
            gen.AvanzarAlSiguientePiso(puerta);
    }

    private void InicializarSiEsNecesario()
    {
        if (fuenteUI == null)
        {
            fuenteUI = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (fuenteUI == null)
                fuenteUI = Font.CreateDynamicFontFromOSFont("Arial", 16);
        }

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        if (textoHudPiso == null)
            CrearHudPiso(canvas.transform);

        if (panelModal == null)
            CrearPanelModal(canvas.transform);

        if (botonEntrar != null)
        {
            botonEntrar.onClick.RemoveListener(AlConfirmarEntrar);
            botonEntrar.onClick.AddListener(AlConfirmarEntrar);
        }

        if (botonCancelar != null)
        {
            botonCancelar.onClick.RemoveListener(Cerrar);
            botonCancelar.onClick.AddListener(Cerrar);
        }
    }

    private void CrearHudPiso(Transform canvasTransform)
    {
        Transform[] existentes = canvasTransform.GetComponentsInChildren<Transform>(true);
        for (int i = existentes.Length - 1; i >= 0; i--)
        {
            if (existentes[i] != null && existentes[i].name == "HUD_PisoActual")
                Destroy(existentes[i].gameObject);
        }

        Transform padreHud = canvasTransform.Find("HUD_Group");
        if (padreHud == null || !EsContenedorPantallaCompleta(padreHud as RectTransform))
            padreHud = canvasTransform;

        GameObject hudObj = new GameObject("HUD_PisoActual", typeof(RectTransform), typeof(Image));
        hudObj.transform.SetParent(padreHud, false);

        RectTransform rect = hudObj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(140f, 38f);
        rect.localScale = Vector3.one;

        Image bg = hudObj.GetComponent<Image>();
        bg.color = new Color(0.08f, 0.08f, 0.11f, 0.78f);
        bg.raycastTarget = false;

        GameObject txtObj = new GameObject("TextoPiso", typeof(RectTransform), typeof(Text));
        txtObj.transform.SetParent(hudObj.transform, false);

        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;

        textoHudPiso = txtObj.GetComponent<Text>();
        textoHudPiso.font = fuenteUI;
        textoHudPiso.fontSize = 20;
        textoHudPiso.fontStyle = FontStyle.Bold;
        textoHudPiso.alignment = TextAnchor.MiddleCenter;
        textoHudPiso.color = new Color(0.92f, 0.9f, 0.84f, 1f);
        textoHudPiso.raycastTarget = false;
        textoHudPiso.text = "Piso 1";
    }

    private static bool EsContenedorPantallaCompleta(RectTransform rt)
    {
        if (rt == null) return false;
        return rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one;
    }

    private void CrearPanelModal(Transform canvasTransform)
    {
        // Fondo oscuro semitransparente que bloquea clics detrás
        panelModal = new GameObject("PortalConfirmPanel", typeof(RectTransform), typeof(Image));
        panelModal.transform.SetParent(canvasTransform, false);

        RectTransform bgRect = panelModal.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image overlay = panelModal.GetComponent<Image>();
        overlay.color = new Color(0.03f, 0.03f, 0.05f, 0.72f);

        // Caja modal centrada estilo oscuro del HUD
        GameObject caja = new GameObject("CajaModal", typeof(RectTransform), typeof(Image));
        caja.transform.SetParent(panelModal.transform, false);

        RectTransform cajaRect = caja.GetComponent<RectTransform>();
        cajaRect.anchorMin = new Vector2(0.5f, 0.5f);
        cajaRect.anchorMax = new Vector2(0.5f, 0.5f);
        cajaRect.pivot = new Vector2(0.5f, 0.5f);
        cajaRect.sizeDelta = new Vector2(540f, 340f);

        Image cajaBg = caja.GetComponent<Image>();
        cajaBg.color = new Color(0.11f, 0.11f, 0.15f, 0.96f);

        Outline borde = caja.AddComponent<Outline>();
        borde.effectColor = new Color(0.35f, 0.35f, 0.45f, 0.9f);
        borde.effectDistance = new Vector2(2f, -2f);

        // Título
        textoTitulo = CrearTexto(
            caja.transform, "Titulo", 26, FontStyle.Bold,
            new Color(0.95f, 0.92f, 0.84f, 1f),
            new Vector2(0f, 118f), new Vector2(480f, 44f));

        // Escalado permanente
        textoEscaladoPermanente = CrearTexto(
            caja.transform, "EscaladoPermanente", 16, FontStyle.Normal,
            new Color(0.78f, 0.80f, 0.85f, 1f),
            new Vector2(0f, 52f), new Vector2(480f, 64f));

        // Modificador temporal destacado
        GameObject cajaMod = new GameObject("CajaModificador", typeof(RectTransform), typeof(Image));
        cajaMod.transform.SetParent(caja.transform, false);
        RectTransform modRect = cajaMod.GetComponent<RectTransform>();
        modRect.anchorMin = new Vector2(0.5f, 0.5f);
        modRect.anchorMax = new Vector2(0.5f, 0.5f);
        modRect.anchoredPosition = new Vector2(0f, -34f);
        modRect.sizeDelta = new Vector2(480f, 88f);
        cajaMod.GetComponent<Image>().color = new Color(0.07f, 0.07f, 0.10f, 0.9f);

        textoModificadorTemporal = CrearTexto(
            cajaMod.transform, "ModificadorTemporal", 16, FontStyle.Normal,
            new Color(0.95f, 0.95f, 0.95f, 1f),
            Vector2.zero, new Vector2(450f, 76f));
        textoModificadorTemporal.supportRichText = true;

        // Botones
        botonEntrar = CrearBoton(
            caja.transform, "BotonEntrar", "Entrar",
            new Color(0.18f, 0.48f, 0.32f, 1f),
            new Vector2(-110f, -120f));

        botonCancelar = CrearBoton(
            caja.transform, "BotonCancelar", "Cancelar",
            new Color(0.32f, 0.22f, 0.24f, 1f),
            new Vector2(110f, -120f));

        panelModal.SetActive(false);
    }

    private Text CrearTexto(Transform parent, string nombre, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        Text txt = obj.GetComponent<Text>();
        txt.font = fuenteUI;
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.color = color;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        return txt;
    }

    private Button CrearBoton(Transform parent, string nombre, string etiqueta, Color colorFondo, Vector2 pos)
    {
        GameObject obj = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = new Vector2(175f, 44f);

        Image img = obj.GetComponent<Image>();
        img.color = colorFondo;

        Button btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;

        Text txt = CrearTexto(obj.transform, "Texto", 18, FontStyle.Bold, Color.white, Vector2.zero, new Vector2(165f, 38f));
        txt.text = etiqueta;

        return btn;
    }
}

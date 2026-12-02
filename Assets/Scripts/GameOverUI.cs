using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Ventana modal de Game Over en SampleScene. Se construye automáticamente en el Canvas si no existe.
/// </summary>
public class GameOverUI : MonoBehaviour
{
    public static GameOverUI Instance { get; private set; }
    public static bool EstaAbiertoGlobal => Instance != null && Instance.EstaAbierto;

    [Header("Referencias UI (opcionales, se crean automáticamente si faltan)")]
    [SerializeField] private GameObject panelModal;
    [SerializeField] private Text textoTitulo;
    [SerializeField] private Text textoPisoAlcanzado;
    [SerializeField] private Button botonReintentar;
    [SerializeField] private Button botonVolverMenu;

    [Header("Escenas")]
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private Font fuenteUI;

    public bool EstaAbierto => panelModal != null && panelModal.activeSelf;

    public static GameOverUI ObtenerOInstanciar()
    {
        if (Instance != null)
            return Instance;

        GameOverUI existente = FindAnyObjectByType<GameOverUI>();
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

        GameOverUI nuevo = canvas.gameObject.AddComponent<GameOverUI>();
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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void Mostrar(int pisoAlcanzado)
    {
        InicializarSiEsNecesario();

        if (textoTitulo != null)
            textoTitulo.text = "HAS MUERTO";

        if (textoPisoAlcanzado != null)
            textoPisoAlcanzado.text = $"Piso alcanzado: {Mathf.Max(1, pisoAlcanzado)}";

        if (panelModal != null)
        {
            panelModal.transform.SetAsLastSibling();
            panelModal.SetActive(true);
        }

        Time.timeScale = 0f;
        GameInputState.IsUIOpen = true;
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SaveSystem.CargarAlIniciar = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SceneManager.LoadScene(mainMenuSceneName);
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

        if (panelModal == null)
        {
            Transform existente = canvas.transform.Find("GameOverPanel");
            if (existente != null)
                panelModal = existente.gameObject;
            else
                CrearPanelModal(canvas.transform);
        }

        if (botonReintentar != null)
        {
            botonReintentar.onClick.RemoveListener(Reintentar);
            botonReintentar.onClick.AddListener(Reintentar);
        }

        if (botonVolverMenu != null)
        {
            botonVolverMenu.onClick.RemoveListener(VolverAlMenu);
            botonVolverMenu.onClick.AddListener(VolverAlMenu);
        }
    }

    private void CrearPanelModal(Transform canvasTransform)
    {
        // Fondo oscuro semitransparente que bloquea clics detrás
        panelModal = new GameObject("GameOverPanel", typeof(RectTransform), typeof(Image));
        panelModal.transform.SetParent(canvasTransform, false);

        RectTransform bgRect = panelModal.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        Image overlay = panelModal.GetComponent<Image>();
        overlay.color = new Color(0.02f, 0.01f, 0.02f, 0.84f);

        // Caja modal centrada
        GameObject caja = new GameObject("CajaGameOver", typeof(RectTransform), typeof(Image));
        caja.transform.SetParent(panelModal.transform, false);

        RectTransform cajaRect = caja.GetComponent<RectTransform>();
        cajaRect.anchorMin = new Vector2(0.5f, 0.5f);
        cajaRect.anchorMax = new Vector2(0.5f, 0.5f);
        cajaRect.pivot = new Vector2(0.5f, 0.5f);
        cajaRect.sizeDelta = new Vector2(480f, 300f);

        Image cajaBg = caja.GetComponent<Image>();
        cajaBg.color = new Color(0.09f, 0.07f, 0.09f, 0.97f);

        Outline borde = caja.AddComponent<Outline>();
        borde.effectColor = new Color(0.55f, 0.22f, 0.18f, 0.92f);
        borde.effectDistance = new Vector2(2f, -2f);

        // Título en rojo oscuro / carmesí
        textoTitulo = CrearTexto(
            caja.transform, "Titulo", 38, FontStyle.Bold,
            new Color(0.84f, 0.18f, 0.16f, 1f),
            new Vector2(0f, 84f), new Vector2(420f, 56f));
        textoTitulo.text = "HAS MUERTO";

        // Piso alcanzado
        textoPisoAlcanzado = CrearTexto(
            caja.transform, "TextoPisoAlcanzado", 20, FontStyle.Normal,
            new Color(0.82f, 0.72f, 0.45f, 1f),
            new Vector2(0f, 20f), new Vector2(400f, 40f));
        textoPisoAlcanzado.text = "Piso alcanzado: 1";

        // Botones
        botonReintentar = CrearBoton(
            caja.transform, "BotonReintentar", "Reintentar",
            new Color(0.45f, 0.16f, 0.16f, 1f),
            new Vector2(-105f, -72f));

        botonVolverMenu = CrearBoton(
            caja.transform, "BotonVolverMenu", "Volver al Menú",
            new Color(0.22f, 0.21f, 0.26f, 1f),
            new Vector2(105f, -72f));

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
        rect.sizeDelta = new Vector2(180f, 46f);

        Image img = obj.GetComponent<Image>();
        img.color = colorFondo;

        Button btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;

        Text txt = CrearTexto(obj.transform, "Texto", 18, FontStyle.Bold, Color.white, Vector2.zero, new Vector2(170f, 38f));
        txt.text = etiqueta;

        return btn;
    }
}

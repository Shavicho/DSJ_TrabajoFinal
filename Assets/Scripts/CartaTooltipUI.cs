using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Panel flotante en el Canvas que muestra la vista ampliada y estadísticas de una carta al pasar el cursor.
/// </summary>
public class CartaTooltipUI : MonoBehaviour
{
    public static CartaTooltipUI Instance { get; private set; }

    private RectTransform panelRect;
    private RectTransform canvasRect;
    private Canvas parentCanvas;
    private Image previewImage;
    private Text textoTitulo;
    private Text textoTipo;
    private Text textoTags;
    private Text textoDescripcion;
    private Text textoStats;

    private GestorHechizos gestorHechizos;
    private MonoBehaviour objetoActual;
    private Font fuenteUI;

    private static readonly Vector2 OffsetCursor = new Vector2(22f, -22f);

    public static CartaTooltipUI ObtenerOInstanciar(Transform canvasTransform = null)
    {
        if (Instance != null) return Instance;

        Instance = FindAnyObjectByType<CartaTooltipUI>(FindObjectsInactive.Include);
        if (Instance != null) return Instance;

        Transform destinoCanvas = canvasTransform;
        if (destinoCanvas == null)
        {
            Canvas canvas = FindAnyObjectByType<Canvas>();
            if (canvas != null) destinoCanvas = canvas.transform;
        }
        if (destinoCanvas == null) return null;

        GameObject go = new GameObject("CartaTooltipUI", typeof(RectTransform));
        go.transform.SetParent(destinoCanvas, false);
        Instance = go.AddComponent<CartaTooltipUI>();
        return Instance;
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        ConstruirUI();
        Ocultar();
    }

    void Update()
    {
        if (panelRect == null || !panelRect.gameObject.activeSelf) return;

        if (!GameInputState.IsUIOpen || objetoActual == null || !objetoActual.gameObject.activeInHierarchy)
        {
            Ocultar();
            return;
        }

        ActualizarPosicion(Input.mousePosition);
    }

    public void Mostrar(AtributosCarta atributos, Sprite spriteCarta, CartaArrastrable origen, Vector2 screenPos)
    {
        if (atributos == null) return;
        if (panelRect == null) ConstruirUI();

        objetoActual = origen;

        if (previewImage != null)
        {
            previewImage.sprite = spriteCarta;
            previewImage.color = Color.white;
            previewImage.gameObject.SetActive(spriteCarta != null);
        }

        string titulo = string.IsNullOrWhiteSpace(atributos.nombreCarta)
            ? FormatearNombreEfecto(atributos.efecto)
            : atributos.nombreCarta;
        int nivel = Mathf.Max(1, atributos.nivelCarta);
        textoTitulo.text = $"{titulo} (Nv. {nivel})";

        bool esHechizo = atributos.tipo == AtributosCarta.TipoDeCarta.HechizoBase;
        textoTipo.text = esHechizo ? $"Hechizo Base • Nv. {nivel}" : $"Modificador • Nv. {nivel}";
        textoTipo.color = esHechizo
            ? new Color(0.95f, 0.72f, 0.35f, 1f)
            : new Color(0.55f, 0.85f, 0.98f, 1f);

        textoTags.text = FormatearTags(atributos, esHechizo);
        textoTags.gameObject.SetActive(!string.IsNullOrEmpty(textoTags.text));

        textoDescripcion.text = string.IsNullOrWhiteSpace(atributos.descripcion)
            ? "Sin descripción."
            : atributos.descripcion;

        string stats = FormatearEstadisticas(atributos, esHechizo);
        textoStats.text = stats;
        textoStats.gameObject.SetActive(!string.IsNullOrEmpty(stats));

        panelRect.gameObject.SetActive(true);
        transform.SetAsLastSibling();
        LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);
        ActualizarPosicion(screenPos);
    }

    public void MostrarGema(DatosGema gema, Sprite spriteGema, GemaItem origen, Vector2 screenPos)
    {
        if (gema == null) return;
        if (panelRect == null) ConstruirUI();

        objetoActual = origen;

        if (previewImage != null)
        {
            previewImage.sprite = spriteGema;
            previewImage.color = gema.ObtenerColorVisual();
            previewImage.gameObject.SetActive(spriteGema != null);
        }

        textoTitulo.text = gema.ObtenerNombreCompleto();

        string nombreColor;
        switch (gema.color)
        {
            case ColorGema.Rubi: nombreColor = "Rubí"; break;
            case ColorGema.Zafiro: nombreColor = "Zafiro"; break;
            case ColorGema.Esmeralda: nombreColor = "Esmeralda"; break;
            case ColorGema.Topacio: nombreColor = "Topacio"; break;
            default: nombreColor = gema.color.ToString(); break;
        }

        textoTipo.text = $"Gema {nombreColor} • Grado {gema.ObtenerRomanoGrado()}";
        textoTipo.color = gema.ObtenerColorGrado();

        textoTags.text = $"Piso de origen: {Mathf.Max(1, gema.pisoGeneracion)}";
        textoTags.gameObject.SetActive(true);

        textoDescripcion.text = "Engarzable en el Amuleto Arcano para potenciar atributos.";

        StringBuilder sb = new StringBuilder();
        if (gema.afijos != null)
        {
            for (int i = 0; i < gema.afijos.Count; i++)
            {
                if (gema.afijos[i] != null)
                {
                    sb.AppendLine($"• {gema.afijos[i].FormatearDescripcion()}");
                }
            }
        }

        string stats = sb.ToString().TrimEnd();
        textoStats.text = stats;
        textoStats.gameObject.SetActive(!string.IsNullOrEmpty(stats));

        panelRect.gameObject.SetActive(true);
        transform.SetAsLastSibling();
        LayoutRebuilder.ForceRebuildLayoutImmediate(panelRect);
        ActualizarPosicion(screenPos);
    }

    public void Ocultar(MonoBehaviour origen = null)
    {
        if (origen != null && objetoActual != null && origen != objetoActual) return;
        objetoActual = null;
        if (panelRect != null) panelRect.gameObject.SetActive(false);
    }

    private void ActualizarPosicion(Vector2 screenPos)
    {
        if (canvasRect == null || panelRect == null) return;

        Camera cam = parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? parentCanvas.worldCamera
            : null;

        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPos, cam, out Vector2 localPoint))
            return;

        Vector2 size = panelRect.rect.size;
        Vector2 pos = localPoint + OffsetCursor;

        Rect bounds = canvasRect.rect;
        float minX = bounds.xMin + 12f;
        float maxX = bounds.xMax - size.x - 12f;
        float minY = bounds.yMin + size.y + 12f;
        float maxY = bounds.yMax - 12f;

        if (pos.x > maxX) pos.x = localPoint.x - size.x - 16f;
        if (pos.x < minX) pos.x = minX;
        if (pos.y < minY) pos.y = localPoint.y + size.y + 16f;
        if (pos.y > maxY) pos.y = maxY;

        panelRect.anchoredPosition = pos;
    }

    private string FormatearTags(AtributosCarta atributos, bool esHechizo)
    {
        List<AtributosCarta.TagCarta> lista = esHechizo ? atributos.tagsPropios : atributos.tagsRequeridos;
        string prefijo = esHechizo ? "Tags: " : "Requiere: ";

        if (lista == null || lista.Count == 0)
            return esHechizo ? string.Empty : prefijo + "General";

        return prefijo + string.Join(", ", lista);
    }

    private string FormatearEstadisticas(AtributosCarta atributos, bool esHechizo)
    {
        StringBuilder sb = new StringBuilder();

        if (esHechizo)
        {
            if (gestorHechizos == null) gestorHechizos = FindAnyObjectByType<GestorHechizos>();
            HechizoBase hechizo = gestorHechizos != null ? gestorHechizos.ObtenerHechizo(atributos.efecto) : null;

            if (hechizo != null)
            {
                float bonoDanoPct = atributos.ObtenerPorcentajeDanoEfectivo();
                float danoEscalado = hechizo.BaseDamage * (1f + bonoDanoPct / 100f);
                string sufijoDano = bonoDanoPct > 0f ? $" (+{bonoDanoPct:0.#}%)" : string.Empty;
                sb.AppendLine($"• Daño: {danoEscalado:0.##}{sufijoDano}");

                if (hechizo is InvocarZombieSkill zombieSkill)
                {
                    float bonoVidaPct = atributos.ObtenerPorcentajeVidaEfectivo();
                    float vidaEscalada = zombieSkill.VidaBase * (1f + bonoVidaPct / 100f);
                    string sufijoVida = bonoVidaPct > 0f ? $" (+{bonoVidaPct:0.#}%)" : string.Empty;
                    sb.AppendLine($"• Vida zombi: {vidaEscalada:0.##}{sufijoVida}");
                }

                string textoMana = hechizo.EsCanalizado
                    ? $"• Coste de maná: {hechizo.ObtenerCosteManaCanalizacionPorSegundo():0.##}/s"
                    : $"• Coste de maná: {hechizo.ManaCost:0.##}";
                sb.AppendLine(textoMana);
                sb.AppendLine($"• Cooldown: {hechizo.Cooldown:0.##} s");
            }
        }
        else
        {
            float pctDano = atributos.ObtenerPorcentajeDanoEfectivo();
            float pctVida = atributos.ObtenerPorcentajeVidaEfectivo();
            float pctArea = atributos.ObtenerPorcentajeAreaEfectivo();

            if (!Mathf.Approximately(pctDano, 0f))
                sb.AppendLine($"• {FormatearSigno(pctDano)}% Daño");
            if (!Mathf.Approximately(pctArea, 0f))
                sb.AppendLine($"• {FormatearSigno(pctArea)}% Área");
            if (atributos.proyectilesExtra != 0)
                sb.AppendLine($"• Proyectiles / Límite extra: {(atributos.proyectilesExtra > 0 ? "+" : "")}{atributos.proyectilesExtra}");
            if (!Mathf.Approximately(pctVida, 0f))
                sb.AppendLine($"• {FormatearSigno(pctVida)}% Vida");
            if (!Mathf.Approximately(atributos.velocidadAtaqueExtra, 0f))
                sb.AppendLine($"• Velocidad de ataque: {FormatearSigno(atributos.velocidadAtaqueExtra)}");
            if (!Mathf.Approximately(atributos.reduccionCooldownExtra, 0f))
                sb.AppendLine($"• Reducción de cooldown: -{atributos.reduccionCooldownExtra:0.##} s");
        }

        return sb.ToString().TrimEnd();
    }

    private static string FormatearSigno(float valor) => valor > 0f ? $"+{valor:0.##}" : $"{valor:0.##}";

    private static string FormatearNombreEfecto(AtributosCarta.TipoEfecto efecto)
    {
        switch (efecto)
        {
            case AtributosCarta.TipoEfecto.BolaDeFuego: return "Bola de Fuego";
            case AtributosCarta.TipoEfecto.DanoAumentado: return "Daño Aumentado";
            case AtributosCarta.TipoEfecto.InvocarZombie: return "Invocar Zombi";
            case AtributosCarta.TipoEfecto.TormentaHielo: return "Tormenta Glacial";
            default: return efecto.ToString();
        }
    }

    private void ConstruirUI()
    {
        fuenteUI = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        parentCanvas = GetComponentInParent<Canvas>();
        if (parentCanvas != null) canvasRect = parentCanvas.GetComponent<RectTransform>();

        panelRect = GetComponent<RectTransform>();
        if (panelRect == null) panelRect = gameObject.AddComponent<RectTransform>();

        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0f, 1f);
        panelRect.sizeDelta = new Vector2(310f, 0f);

        CanvasGroup cg = GetComponent<CanvasGroup>();
        if (cg == null) cg = gameObject.AddComponent<CanvasGroup>();
        cg.blocksRaycasts = false;
        cg.interactable = false;

        Image fondo = GetComponent<Image>();
        if (fondo == null) fondo = gameObject.AddComponent<Image>();
        fondo.color = new Color(0.08f, 0.08f, 0.11f, 0.96f);
        fondo.raycastTarget = false;

        Outline borde = GetComponent<Outline>();
        if (borde == null) borde = gameObject.AddComponent<Outline>();
        borde.effectColor = new Color(0.65f, 0.52f, 0.28f, 0.9f);
        borde.effectDistance = new Vector2(2f, -2f);

        VerticalLayoutGroup layout = GetComponent<VerticalLayoutGroup>();
        if (layout == null) layout = gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(14, 14, 14, 14);
        layout.spacing = 8f;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        ContentSizeFitter fitter = GetComponent<ContentSizeFitter>();
        if (fitter == null) fitter = gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        GameObject headerObj = new GameObject("Header", typeof(RectTransform));
        headerObj.transform.SetParent(transform, false);
        HorizontalLayoutGroup headerLayout = headerObj.AddComponent<HorizontalLayoutGroup>();
        headerLayout.spacing = 12f;
        headerLayout.childAlignment = TextAnchor.UpperLeft;
        headerLayout.childControlWidth = true;
        headerLayout.childControlHeight = true;
        headerLayout.childForceExpandWidth = false;
        headerLayout.childForceExpandHeight = false;

        GameObject imgObj = new GameObject("PreviewCarta", typeof(RectTransform));
        imgObj.transform.SetParent(headerObj.transform, false);
        previewImage = imgObj.AddComponent<Image>();
        previewImage.preserveAspect = true;
        previewImage.raycastTarget = false;
        LayoutElement imgLe = imgObj.AddComponent<LayoutElement>();
        imgLe.preferredWidth = 86f;
        imgLe.preferredHeight = 128f;
        imgLe.flexibleWidth = 0f;

        GameObject metaObj = new GameObject("Meta", typeof(RectTransform));
        metaObj.transform.SetParent(headerObj.transform, false);
        VerticalLayoutGroup metaLayout = metaObj.AddComponent<VerticalLayoutGroup>();
        metaLayout.spacing = 4f;
        metaLayout.childControlWidth = true;
        metaLayout.childControlHeight = true;
        metaLayout.childForceExpandWidth = true;
        metaLayout.childForceExpandHeight = false;
        LayoutElement metaLe = metaObj.AddComponent<LayoutElement>();
        metaLe.flexibleWidth = 1f;

        textoTitulo = CrearTexto(metaObj.transform, "Titulo", 18, FontStyle.Bold, new Color(0.98f, 0.94f, 0.82f, 1f));
        textoTipo = CrearTexto(metaObj.transform, "Tipo", 13, FontStyle.Bold, new Color(0.95f, 0.72f, 0.35f, 1f));
        textoTags = CrearTexto(metaObj.transform, "Tags", 12, FontStyle.Italic, new Color(0.75f, 0.78f, 0.86f, 1f));

        textoDescripcion = CrearTexto(transform, "Descripcion", 13, FontStyle.Normal, new Color(0.88f, 0.88f, 0.91f, 1f));
        textoStats = CrearTexto(transform, "Estadisticas", 13, FontStyle.Normal, new Color(0.68f, 0.94f, 0.72f, 1f));
    }

    private Text CrearTexto(Transform parent, string nombre, int fontSize, FontStyle style, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        Text txt = go.AddComponent<Text>();
        txt.font = fuenteUI;
        txt.fontSize = fontSize;
        txt.fontStyle = style;
        txt.color = color;
        txt.horizontalOverflow = HorizontalWrapMode.Wrap;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.raycastTarget = false;
        return txt;
    }
}

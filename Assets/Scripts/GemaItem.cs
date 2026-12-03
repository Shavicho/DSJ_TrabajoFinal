using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public enum ColorGema
{
    Rubi,
    Zafiro,
    Esmeralda,
    Topacio,
    Amatista
}

public enum GradoGema
{
    Grado1 = 1,
    Grado2 = 2,
    Grado3 = 3
}

public enum TipoAfijoGema
{
    // Rubí
    VidaPlana,
    PorcentajeVida,
    RegeneracionVida,
    ArmaduraPlana,
    PorcentajeArmadura,

    // Zafiro
    ManaPlano,
    PorcentajeMana,
    RegeneracionMana,
    ReduccionCosteMana,

    // Esmeralda
    ProbabilidadCritico,
    MultiplicadorCritico,
    VelocidadMovimiento,
    ReduccionCooldown,

    // Topacio
    DanoFuego,
    DanoHielo,
    DanoNaturaleza,
    DanoInvocaciones,
    DanoGlobal,

    // Amatista
    PorcentajeArea,
    PorcentajeVidaInvocaciones,
    VelocidadAtaqueInvocaciones,
    RoboVidaHechizos
}

[Serializable]
public class AfijoGema
{
    public TipoAfijoGema tipo;
    public float valor;

    public AfijoGema() { }

    public AfijoGema(TipoAfijoGema tipo, float valor)
    {
        this.tipo = tipo;
        this.valor = valor;
    }

    public string FormatearDescripcion()
    {
        switch (tipo)
        {
            case TipoAfijoGema.VidaPlana: return $"+{valor:0} Vida Máxima";
            case TipoAfijoGema.PorcentajeVida: return $"+{valor:0.#}% Vida Máxima";
            case TipoAfijoGema.RegeneracionVida: return $"+{valor:0.#} Regeneración de Vida/s";
            case TipoAfijoGema.ArmaduraPlana: return $"+{valor:0} Armadura";
            case TipoAfijoGema.PorcentajeArmadura: return $"+{valor:0.#}% Armadura";

            case TipoAfijoGema.ManaPlano: return $"+{valor:0} Maná Máximo";
            case TipoAfijoGema.PorcentajeMana: return $"+{valor:0.#}% Maná Máximo";
            case TipoAfijoGema.RegeneracionMana: return $"+{valor:0.#} Regeneración de Maná/s";
            case TipoAfijoGema.ReduccionCosteMana: return $"-{valor:0.#}% Coste de Maná";

            case TipoAfijoGema.ProbabilidadCritico: return $"+{valor:0.#}% Probabilidad de Crítico";
            case TipoAfijoGema.MultiplicadorCritico: return $"+{valor:0.#}% Multiplicador Crítico";
            case TipoAfijoGema.VelocidadMovimiento: return $"+{valor:0.#}% Velocidad de Movimiento";
            case TipoAfijoGema.ReduccionCooldown: return $"-{valor:0.#}% Reducción de Cooldown";

            case TipoAfijoGema.DanoFuego: return $"+{valor:0.#}% Daño de Fuego";
            case TipoAfijoGema.DanoHielo: return $"+{valor:0.#}% Daño de Hielo";
            case TipoAfijoGema.DanoNaturaleza: return $"+{valor:0.#}% Daño de Naturaleza";
            case TipoAfijoGema.DanoInvocaciones: return $"+{valor:0.#}% Daño de Invocaciones";
            case TipoAfijoGema.DanoGlobal: return $"+{valor:0.#}% Daño Global";

            case TipoAfijoGema.PorcentajeArea: return $"+{valor:0.#}% Área de Efecto";
            case TipoAfijoGema.PorcentajeVidaInvocaciones: return $"+{valor:0.#}% Vida de Invocaciones";
            case TipoAfijoGema.VelocidadAtaqueInvocaciones: return $"+{valor:0.#}% Vel. Ataque de Invocaciones";
            case TipoAfijoGema.RoboVidaHechizos: return $"+{valor:0.#}% Robo de Vida con Hechizos";
            default: return $"{tipo}: +{valor:0.#}";
        }
    }
}

[Serializable]
public class DatosGema
{
    public ColorGema color;
    public GradoGema grado = GradoGema.Grado1;
    public int pisoGeneracion = 1;
    public List<AfijoGema> afijos = new List<AfijoGema>();

    public string ObtenerNombreColor()
    {
        switch (color)
        {
            case ColorGema.Rubi: return "Rubí";
            case ColorGema.Zafiro: return "Zafiro";
            case ColorGema.Esmeralda: return "Esmeralda";
            case ColorGema.Topacio: return "Topacio";
            case ColorGema.Amatista: return "Amatista";
            default: return color.ToString();
        }
    }

    public string ObtenerNombreCompleto()
    {
        return $"Gema {ObtenerNombreColor()} ({ObtenerRomanoGrado()})";
    }

    public string ObtenerRomanoGrado()
    {
        switch (grado)
        {
            case GradoGema.Grado1: return "I";
            case GradoGema.Grado2: return "II";
            case GradoGema.Grado3: return "III";
            default: return "I";
        }
    }

    public Color ObtenerColorVisual()
    {
        switch (color)
        {
            case ColorGema.Rubi: return new Color(0.92f, 0.22f, 0.25f, 1f);
            case ColorGema.Zafiro: return new Color(0.22f, 0.56f, 0.96f, 1f);
            case ColorGema.Esmeralda: return new Color(0.20f, 0.84f, 0.42f, 1f);
            case ColorGema.Topacio: return new Color(0.96f, 0.80f, 0.20f, 1f);
            case ColorGema.Amatista: return new Color(0.68f, 0.30f, 0.96f, 1f);
            default: return Color.white;
        }
    }

    public Color ObtenerColorGrado()
    {
        switch (grado)
        {
            case GradoGema.Grado1: return new Color(0.45f, 0.92f, 0.52f, 1f); // Blanco/Verde
            case GradoGema.Grado2: return new Color(0.38f, 0.72f, 1f, 1f);    // Azul/Dorado
            case GradoGema.Grado3: return new Color(0.82f, 0.38f, 1f, 1f);    // Morado/Naranja
            default: return Color.white;
        }
    }

    public static DatosGema GenerarAleatoria(int pisoActual)
    {
        float tiradaGrado = UnityEngine.Random.value;
        GradoGema gradoElegido;
        if (tiradaGrado < 0.60f)
            gradoElegido = GradoGema.Grado1;
        else if (tiradaGrado < 0.90f)
            gradoElegido = GradoGema.Grado2;
        else
            gradoElegido = GradoGema.Grado3;

        return GenerarDeGrado(pisoActual, gradoElegido);
    }

    public static DatosGema GenerarDeGrado(int pisoActual, GradoGema gradoElegido)
    {
        int piso = Mathf.Max(1, pisoActual);
        float escaladoPiso = 1f + (piso - 1) * 0.15f;

        ColorGema colorElegido = (ColorGema)UnityEngine.Random.Range(0, 5);
        int cantidadAfijos = (int)gradoElegido;

        DatosGema gema = new DatosGema
        {
            color = colorElegido,
            grado = gradoElegido,
            pisoGeneracion = piso,
            afijos = new List<AfijoGema>(cantidadAfijos)
        };

        List<TipoAfijoGema> pool = ObtenerPoolPorColor(colorElegido);
        for (int i = 0; i < cantidadAfijos && pool.Count > 0; i++)
        {
            TipoAfijoGema afijoElegido = SeleccionarAfijoPonderado(colorElegido, pool);
            pool.Remove(afijoElegido);

            float valor = GenerarValorAfijo(afijoElegido, escaladoPiso);
            gema.afijos.Add(new AfijoGema(afijoElegido, valor));
        }

        return gema;
    }

    private static List<TipoAfijoGema> ObtenerPoolPorColor(ColorGema color)
    {
        switch (color)
        {
            case ColorGema.Rubi:
                return new List<TipoAfijoGema>
                {
                    TipoAfijoGema.VidaPlana,
                    TipoAfijoGema.PorcentajeVida,
                    TipoAfijoGema.RegeneracionVida,
                    TipoAfijoGema.ArmaduraPlana,
                    TipoAfijoGema.PorcentajeArmadura
                };
            case ColorGema.Zafiro:
                return new List<TipoAfijoGema>
                {
                    TipoAfijoGema.ManaPlano,
                    TipoAfijoGema.PorcentajeMana,
                    TipoAfijoGema.RegeneracionMana,
                    TipoAfijoGema.ReduccionCosteMana
                };
            case ColorGema.Esmeralda:
                return new List<TipoAfijoGema>
                {
                    TipoAfijoGema.ProbabilidadCritico,
                    TipoAfijoGema.MultiplicadorCritico,
                    TipoAfijoGema.VelocidadMovimiento,
                    TipoAfijoGema.ReduccionCooldown
                };
            case ColorGema.Topacio:
                return new List<TipoAfijoGema>
                {
                    TipoAfijoGema.DanoFuego,
                    TipoAfijoGema.DanoHielo,
                    TipoAfijoGema.DanoNaturaleza,
                    TipoAfijoGema.DanoInvocaciones,
                    TipoAfijoGema.DanoGlobal
                };
            case ColorGema.Amatista:
                return new List<TipoAfijoGema>
                {
                    TipoAfijoGema.PorcentajeArea,
                    TipoAfijoGema.PorcentajeVidaInvocaciones,
                    TipoAfijoGema.VelocidadAtaqueInvocaciones,
                    TipoAfijoGema.RoboVidaHechizos
                };
            default:
                return new List<TipoAfijoGema>();
        }
    }

    private static TipoAfijoGema SeleccionarAfijoPonderado(ColorGema color, List<TipoAfijoGema> pool)
    {
        if (color != ColorGema.Topacio || !pool.Contains(TipoAfijoGema.DanoGlobal))
        {
            return pool[UnityEngine.Random.Range(0, pool.Count)];
        }

        // Topacio: Daño Global tiene menor probabilidad que los específicos
        float pesoTotal = 0f;
        for (int i = 0; i < pool.Count; i++)
        {
            pesoTotal += pool[i] == TipoAfijoGema.DanoGlobal ? 0.35f : 1f;
        }

        float tirada = UnityEngine.Random.Range(0f, pesoTotal);
        float acumulado = 0f;
        for (int i = 0; i < pool.Count; i++)
        {
            acumulado += pool[i] == TipoAfijoGema.DanoGlobal ? 0.35f : 1f;
            if (tirada <= acumulado)
            {
                return pool[i];
            }
        }

        return pool[pool.Count - 1];
    }

    private static float GenerarValorAfijo(TipoAfijoGema tipo, float escaladoPiso)
    {
        float min, max;
        bool esEntero = false;

        switch (tipo)
        {
            case TipoAfijoGema.VidaPlana:
                min = 12f; max = 28f; esEntero = true; break;
            case TipoAfijoGema.PorcentajeVida:
                min = 4f; max = 10f; break;
            case TipoAfijoGema.RegeneracionVida:
                min = 0.8f; max = 2.5f; break;
            case TipoAfijoGema.ArmaduraPlana:
                min = 8f; max = 20f; esEntero = true; break;
            case TipoAfijoGema.PorcentajeArmadura:
                min = 5f; max = 14f; break;

            case TipoAfijoGema.ManaPlano:
                min = 10f; max = 25f; esEntero = true; break;
            case TipoAfijoGema.PorcentajeMana:
                min = 4f; max = 10f; break;
            case TipoAfijoGema.RegeneracionMana:
                min = 0.8f; max = 2.5f; break;
            case TipoAfijoGema.ReduccionCosteMana:
                min = 3f; max = 8f; break;

            case TipoAfijoGema.ProbabilidadCritico:
                min = 3f; max = 8f; break;
            case TipoAfijoGema.MultiplicadorCritico:
                min = 10f; max = 25f; break;
            case TipoAfijoGema.VelocidadMovimiento:
                min = 4f; max = 10f; break;
            case TipoAfijoGema.ReduccionCooldown:
                min = 3f; max = 8f; break;

            case TipoAfijoGema.DanoFuego:
            case TipoAfijoGema.DanoHielo:
            case TipoAfijoGema.DanoNaturaleza:
            case TipoAfijoGema.DanoInvocaciones:
                min = 8f; max = 18f; break;
            case TipoAfijoGema.DanoGlobal:
                min = 4f; max = 10f; break;

            case TipoAfijoGema.PorcentajeArea:
                min = 6f; max = 12f; break;
            case TipoAfijoGema.PorcentajeVidaInvocaciones:
                min = 10f; max = 20f; break;
            case TipoAfijoGema.VelocidadAtaqueInvocaciones:
                min = 6f; max = 12f; break;
            case TipoAfijoGema.RoboVidaHechizos:
                min = 1.5f; max = 3.5f; break;
            default:
                min = 1f; max = 5f; break;
        }

        float raw = UnityEngine.Random.Range(min, max) * escaladoPiso;
        return esEntero ? Mathf.Round(raw) : Mathf.Round(raw * 10f) / 10f;
    }
}

public class GemaItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private DatosGema datos = new DatosGema();

    [HideInInspector] public Transform padreOriginal;

    private CanvasGroup canvasGroup;
    private Transform canvasPrincipal;
    private Image miImagen;
    private Outline bordeGrado;
    private TextMeshProUGUI etiquetaGrado;
    private bool estaArrastrando;

    private static Sprite spriteCircularFallback;
    private static readonly Dictionary<ColorGema, Sprite> spritesRealesCache = new Dictionary<ColorGema, Sprite>();

    public DatosGema Datos => datos;

    void Awake()
    {
        InicializarComponentes();
        RefrescarVisual();
    }

    void OnDisable()
    {
        estaArrastrando = false;
        if (CartaTooltipUI.Instance != null)
        {
            CartaTooltipUI.Instance.Ocultar(this);
        }
    }

    public void Configurar(DatosGema nuevosDatos)
    {
        datos = nuevosDatos ?? new DatosGema();
        InicializarComponentes();
        RefrescarVisual();
    }

    private void InicializarComponentes()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvasPrincipal = canvas.transform;

        miImagen = GetComponent<Image>();
        if (miImagen == null) miImagen = gameObject.AddComponent<Image>();

        miImagen.preserveAspect = true;

        bordeGrado = GetComponent<Outline>();
        if (bordeGrado == null) bordeGrado = gameObject.AddComponent<Outline>();
        bordeGrado.effectDistance = new Vector2(2f, -2f);
        bordeGrado.useGraphicAlpha = false;

        Transform tEtiqueta = transform.Find("EtiquetaGrado");
        if (tEtiqueta != null)
        {
            etiquetaGrado = tEtiqueta.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            GameObject badgeGO = new GameObject("EtiquetaGrado", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            badgeGO.layer = gameObject.layer;
            badgeGO.transform.SetParent(transform, false);

            RectTransform rt = badgeGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(1f, 0f);
            rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-2f, 2f);
            rt.sizeDelta = new Vector2(30f, 18f);

            etiquetaGrado = badgeGO.GetComponent<TextMeshProUGUI>();
            etiquetaGrado.fontSize = 11f;
            etiquetaGrado.fontStyle = FontStyles.Bold;
            etiquetaGrado.alignment = TextAlignmentOptions.BottomRight;
            etiquetaGrado.raycastTarget = false;
            etiquetaGrado.outlineWidth = 0.25f;
            etiquetaGrado.outlineColor = new Color32(0, 0, 0, 230);
        }
    }

    public void RefrescarVisual()
    {
        if (datos == null) return;

        if (miImagen != null)
        {
            Sprite spriteReal = ObtenerSpriteReal(datos.color);
            if (spriteReal != null)
            {
                miImagen.sprite = spriteReal;
                miImagen.color = Color.white;
            }
            else
            {
                miImagen.sprite = ObtenerSpriteCircularPlaceholder();
                miImagen.color = datos.ObtenerColorVisual();
            }
        }

        if (bordeGrado != null)
        {
            bordeGrado.effectColor = datos.ObtenerColorGrado();
        }

        if (etiquetaGrado != null)
        {
            etiquetaGrado.text = datos.ObtenerRomanoGrado();
            etiquetaGrado.color = datos.ObtenerColorGrado();
        }
    }

    public static Sprite ObtenerSpriteReal(ColorGema color)
    {
        if (spritesRealesCache.TryGetValue(color, out Sprite cached) && cached != null)
        {
            return cached;
        }

        string ruta;
        switch (color)
        {
            case ColorGema.Rubi: ruta = "Gemas/gema_roja_cutout"; break;
            case ColorGema.Topacio: ruta = "Gemas/gema_amarilla_cutout"; break;
            case ColorGema.Zafiro: ruta = "Gemas/gema_azul_cutout"; break;
            case ColorGema.Esmeralda: ruta = "Gemas/gema_verde_cutout"; break;
            case ColorGema.Amatista: ruta = "Gemas/gema_violeta_cutout"; break;
            default: return null;
        }

        Sprite loaded = Resources.Load<Sprite>(ruta);
        if (loaded != null)
        {
            spritesRealesCache[color] = loaded;
        }
        return loaded;
    }

    public static Sprite ObtenerSpriteCircularPlaceholder()
    {
        if (spriteCircularFallback != null) return spriteCircularFallback;

        const int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        float center = (size - 1) * 0.5f;
        float radius = size * 0.45f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist <= radius)
                {
                    float alpha = Mathf.Clamp01((radius - dist) * 1.5f);
                    float highlight = Mathf.Clamp01(1f - (Vector2.Distance(new Vector2(x, y), new Vector2(center - 10f, center + 10f)) / radius)) * 0.35f;
                    tex.SetPixel(x, y, new Color(0.85f + highlight, 0.85f + highlight, 0.85f + highlight, alpha));
                }
                else
                {
                    tex.SetPixel(x, y, Color.clear);
                }
            }
        }

        tex.Apply();
        spriteCircularFallback = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
        spriteCircularFallback.name = "GemaCircularPlaceholder";
        return spriteCircularFallback;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (estaArrastrando || datos == null) return;

        if (canvasPrincipal == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null) canvasPrincipal = canvas.transform;
        }

        CartaTooltipUI tooltip = CartaTooltipUI.ObtenerOInstanciar(canvasPrincipal);
        if (tooltip != null)
        {
            Sprite sprite = miImagen != null && miImagen.sprite != null
                ? miImagen.sprite
                : (ObtenerSpriteReal(datos.color) ?? ObtenerSpriteCircularPlaceholder());
            tooltip.MostrarGema(datos, sprite, this, eventData.position);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (CartaTooltipUI.Instance != null)
        {
            CartaTooltipUI.Instance.Ocultar(this);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (estaArrastrando) return;
        InventarioGemasManager.Instance?.SeleccionarGema(this);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        estaArrastrando = true;
        if (CartaTooltipUI.Instance != null)
        {
            CartaTooltipUI.Instance.Ocultar(this);
        }

        InventarioGemasManager.Instance?.SeleccionarGema(this);

        if (canvasPrincipal == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null) canvasPrincipal = canvas.transform;
        }

        padreOriginal = transform.parent;
        if (canvasPrincipal != null)
        {
            transform.SetParent(canvasPrincipal);
        }

        transform.SetAsLastSibling();
        if (canvasGroup != null) canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        estaArrastrando = false;
        if (padreOriginal != null)
        {
            transform.SetParent(padreOriginal, false);
            AjustarTamanoASlot(padreOriginal.GetComponent<RectTransform>());
            transform.SetAsLastSibling();
        }

        if (canvasGroup != null) canvasGroup.blocksRaycasts = true;
    }

    public void AjustarTamano(Vector2 tamanoSlot)
    {
        RectTransform rt = GetComponent<RectTransform>();
        if (rt != null)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = tamanoSlot * 0.85f;
        }
        transform.localPosition = Vector3.zero;
        transform.localScale = Vector3.one;
    }

    public void AjustarTamanoASlot(RectTransform slotRect)
    {
        Vector2 tamanoBase = Vector2.zero;
        if (slotRect != null)
        {
            tamanoBase = slotRect.rect.size;
            if (tamanoBase.x <= 0.01f || tamanoBase.y <= 0.01f)
            {
                tamanoBase = slotRect.sizeDelta;
            }
        }

        if (tamanoBase.x <= 0.01f || tamanoBase.y <= 0.01f)
        {
            tamanoBase = new Vector2(68f, 68f);
        }

        AjustarTamano(tamanoBase);
    }
}

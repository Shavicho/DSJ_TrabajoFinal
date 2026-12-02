using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventarioCartasManager : MonoBehaviour
{
    public const int CartasPorPagina = 20;

    [Header("Referencias de Contenedor y Plantillas")]
    [SerializeField] private Transform contenedorMalla;
    [SerializeField] private GameObject prefabCartaUI;
    [SerializeField] private Sprite spriteMarcoSlot;

    [Header("Controles de Paginación")]
    [SerializeField] private Button botonAnterior;
    [SerializeField] private Button botonSiguiente;
    [SerializeField] private TextMeshProUGUI textoIndicadorPagina;

    [Header("Estilo Visual de Ranuras Vacías")]
    [SerializeField] private Color colorFondoSlot = new Color(0.08f, 0.08f, 0.11f, 0.65f);
    [SerializeField] private Color colorBordeSlot = new Color(0.76f, 0.58f, 0.24f, 0.45f);
    [SerializeField] private Vector2 grosorBordeSlot = new Vector2(1.5f, -1.5f);

    private readonly List<SlotCarta> slots = new List<SlotCarta>();
    private GridLayoutGroup gridLayout;
    private int paginaActual;
    private Coroutine corrutinaAviso;
    private MonoBehaviour hostCorrutinaAviso;

    public int PaginaActual => paginaActual;
    public int TotalPaginas => Mathf.Max(1, Mathf.CeilToInt((float)slots.Count / CartasPorPagina));

    void Awake()
    {
        if (contenedorMalla == null)
        {
            contenedorMalla = transform;
        }

        gridLayout = contenedorMalla.GetComponent<GridLayoutGroup>();

        RecolectarSlotsExistentes();
        AsegurarPaginaCompletaInicial();
        ConfigurarBotonesPaginacion();
        MostrarPagina(0);
    }

    public void PaginaAnterior()
    {
        if (paginaActual > 0)
        {
            MostrarPagina(paginaActual - 1);
        }
    }

    public void PaginaSiguiente()
    {
        if (paginaActual < TotalPaginas - 1)
        {
            MostrarPagina(paginaActual + 1);
        }
    }

    public void MostrarPagina(int indicePagina)
    {
        paginaActual = Mathf.Clamp(indicePagina, 0, TotalPaginas - 1);

        int inicio = paginaActual * CartasPorPagina;
        int fin = inicio + CartasPorPagina;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null)
            {
                slots[i].gameObject.SetActive(i >= inicio && i < fin);
            }
        }

        ActualizarControlesPaginacion();
    }

    public GameObject AgregarCarta(AtributosCarta datosCarta)
    {
        if (datosCarta == null)
        {
            Debug.LogWarning("[InventarioCartasManager] No se puede agregar una carta con datos nulos.");
            return null;
        }

        datosCarta.AsegurarIdCarta();
        AtributosCarta cartaExistente = BuscarCartaPorId(datosCarta.idCarta);
        if (cartaExistente != null)
        {
            cartaExistente.SubirNivel(1);
            string nombreMostrar = string.IsNullOrWhiteSpace(cartaExistente.nombreCarta)
                ? cartaExistente.idCarta
                : cartaExistente.nombreCarta;
            string aviso = $"¡{nombreMostrar} subió a Nv. {cartaExistente.nivelCarta}!";
            Debug.Log($"[InventarioCartasManager] {aviso}");
            MostrarAvisoNivelHUD(aviso);
            return cartaExistente.gameObject;
        }

        SlotCarta slotLibre = ObtenerPrimerSlotLibre();
        if (slotLibre == null)
        {
            slotLibre = CrearPaginaNueva();
        }

        GameObject nuevaCartaGO = InstanciarCartaUI(datosCarta, slotLibre.transform);
        if (nuevaCartaGO == null)
        {
            return null;
        }

        MostrarPagina(paginaActual);
        return nuevaCartaGO;
    }

    private AtributosCarta BuscarCartaPorId(string idCarta)
    {
        if (string.IsNullOrWhiteSpace(idCarta)) return null;

        // 1. Buscar en todos los slots del inventario (Malla_Inventario_Cartas)
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] == null || slots[i].transform.childCount == 0) continue;

            AtributosCarta carta = slots[i].transform.GetChild(0).GetComponent<AtributosCarta>();
            if (CoincideIdCarta(carta, idCarta))
            {
                return carta;
            }
        }

        // 2. Buscar en los sellos equipados (Sello_1..Sello_4, incluyendo pestañas inactivas)
        SelloUnion[] sellos = FindObjectsByType<SelloUnion>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (SelloUnion sello in sellos)
        {
            if (sello == null || sello.todosLosSlots == null) continue;

            foreach (Transform slot in sello.todosLosSlots)
            {
                if (slot == null || slot.childCount == 0) continue;

                AtributosCarta carta = slot.GetChild(0).GetComponent<AtributosCarta>();
                if (CoincideIdCarta(carta, idCarta))
                {
                    return carta;
                }
            }
        }

        return null;
    }

    private static bool CoincideIdCarta(AtributosCarta carta, string idBuscado)
    {
        if (carta == null) return false;
        carta.AsegurarIdCarta();
        return string.Equals(carta.idCarta, idBuscado, System.StringComparison.OrdinalIgnoreCase);
    }

    private void MostrarAvisoNivelHUD(string mensaje)
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        Transform existente = canvas.transform.Find("AvisoSubidaNivelHUD");
        GameObject avisoGO;
        TextMeshProUGUI texto;

        if (existente != null)
        {
            avisoGO = existente.gameObject;
            texto = avisoGO.GetComponent<TextMeshProUGUI>();
        }
        else
        {
            avisoGO = new GameObject("AvisoSubidaNivelHUD", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
            avisoGO.transform.SetParent(canvas.transform, false);

            RectTransform rt = avisoGO.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -24f);
            rt.sizeDelta = new Vector2(520f, 40f);

            texto = avisoGO.GetComponent<TextMeshProUGUI>();
            texto.fontSize = 22f;
            texto.fontStyle = FontStyles.Bold;
            texto.alignment = TextAlignmentOptions.Center;
            texto.color = new Color(1f, 0.88f, 0.35f, 1f);
            texto.raycastTarget = false;
            texto.outlineWidth = 0.25f;
            texto.outlineColor = new Color32(0, 0, 0, 230);
        }

        texto.text = mensaje;
        avisoGO.SetActive(true);
        avisoGO.transform.SetAsLastSibling();

        MonoBehaviour host = ObtenerHostActivoParaCorrutina(canvas);
        if (host != null)
        {
            if (corrutinaAviso != null && hostCorrutinaAviso != null)
            {
                hostCorrutinaAviso.StopCoroutine(corrutinaAviso);
            }

            hostCorrutinaAviso = host;
            corrutinaAviso = host.StartCoroutine(OcultarAvisoTrasEspera(avisoGO));
        }
    }

    private MonoBehaviour ObtenerHostActivoParaCorrutina(Canvas canvas)
    {
        if (gameObject.activeInHierarchy && enabled)
        {
            return this;
        }

        if (LootLabelsUI.Instance != null && LootLabelsUI.Instance.isActiveAndEnabled)
        {
            return LootLabelsUI.Instance;
        }

        if (canvas != null)
        {
            MonoBehaviour[] componentes = canvas.GetComponents<MonoBehaviour>();
            for (int i = 0; i < componentes.Length; i++)
            {
                if (componentes[i] != null && componentes[i].isActiveAndEnabled)
                {
                    return componentes[i];
                }
            }
        }

        LootLabelsUI labelsUI = LootLabelsUI.ObtenerOInstanciar();
        if (labelsUI != null && labelsUI.isActiveAndEnabled)
        {
            return labelsUI;
        }

        return null;
    }

    private System.Collections.IEnumerator OcultarAvisoTrasEspera(GameObject avisoGO)
    {
        yield return new WaitForSecondsRealtime(2.5f);
        if (avisoGO != null)
        {
            avisoGO.SetActive(false);
        }
    }

    private void RecolectarSlotsExistentes()
    {
        slots.Clear();
        for (int i = 0; i < contenedorMalla.childCount; i++)
        {
            Transform hijo = contenedorMalla.GetChild(i);
            SlotCarta slot = hijo.GetComponent<SlotCarta>();
            if (slot != null && !slot.esSlotDeSello)
            {
                AplicarEstiloSlot(slot);
                slots.Add(slot);
            }
        }
    }

    private void AsegurarPaginaCompletaInicial()
    {
        int faltantes = CartasPorPagina - (slots.Count % CartasPorPagina);
        if (slots.Count == 0 || faltantes < CartasPorPagina)
        {
            int cantidadACrear = slots.Count == 0 ? CartasPorPagina : faltantes;
            for (int i = 0; i < cantidadACrear; i++)
            {
                CrearSlotVacio(slots.Count + 1);
            }
        }
    }

    private SlotCarta CrearPaginaNueva()
    {
        SlotCarta primerSlotNuevo = null;
        for (int i = 0; i < CartasPorPagina; i++)
        {
            SlotCarta nuevoSlot = CrearSlotVacio(slots.Count + 1);
            if (i == 0)
            {
                primerSlotNuevo = nuevoSlot;
            }
        }

        return primerSlotNuevo;
    }

    private SlotCarta CrearSlotVacio(int numeroSlot)
    {
        GameObject slotGO = new GameObject($"Slot_Inventario_{numeroSlot}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(SlotCarta));
        slotGO.layer = contenedorMalla.gameObject.layer;
        slotGO.transform.SetParent(contenedorMalla, false);

        RectTransform rt = slotGO.GetComponent<RectTransform>();
        rt.localScale = Vector3.one;
        if (gridLayout != null)
        {
            rt.sizeDelta = gridLayout.cellSize;
        }

        SlotCarta slot = slotGO.GetComponent<SlotCarta>();
        slot.esSlotDeSello = false;

        AplicarEstiloSlot(slot);
        slots.Add(slot);
        return slot;
    }

    private void AplicarEstiloSlot(SlotCarta slot)
    {
        Image img = slot.GetComponent<Image>();
        if (img != null)
        {
            if (spriteMarcoSlot != null && img.sprite == null)
            {
                img.sprite = spriteMarcoSlot;
            }
            img.color = colorFondoSlot;
            img.raycastTarget = true;
        }

        Outline outline = slot.GetComponent<Outline>();
        if (outline == null)
        {
            outline = slot.gameObject.AddComponent<Outline>();
        }
        outline.effectColor = colorBordeSlot;
        outline.effectDistance = grosorBordeSlot;
        outline.useGraphicAlpha = false;
    }

    private SlotCarta ObtenerPrimerSlotLibre()
    {
        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null && slots[i].transform.childCount == 0)
            {
                return slots[i];
            }
        }

        return null;
    }

    private GameObject InstanciarCartaUI(AtributosCarta datosCarta, Transform padreSlot)
    {
        GameObject cartaGO;
        if (prefabCartaUI != null)
        {
            cartaGO = Instantiate(prefabCartaUI, padreSlot, false);
        }
        else
        {
            cartaGO = new GameObject("CartaUI", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup), typeof(AtributosCarta), typeof(CartaArrastrable));
            cartaGO.layer = padreSlot.gameObject.layer;
            cartaGO.transform.SetParent(padreSlot, false);
        }

        cartaGO.name = string.IsNullOrWhiteSpace(datosCarta.nombreCarta) ? "CartaUI" : $"Carta_{datosCarta.nombreCarta}";

        RectTransform rt = cartaGO.GetComponent<RectTransform>();
        rt.localPosition = Vector3.zero;
        rt.localScale = Vector3.one;

        AtributosCarta destino = cartaGO.GetComponent<AtributosCarta>();
        if (destino == null)
        {
            destino = cartaGO.AddComponent<AtributosCarta>();
        }
        CopiarAtributos(datosCarta, destino);

        CartaArrastrable arrastrableOrigen = datosCarta.GetComponent<CartaArrastrable>();
        CartaArrastrable arrastrableDestino = cartaGO.GetComponent<CartaArrastrable>();
        if (arrastrableDestino == null)
        {
            arrastrableDestino = cartaGO.AddComponent<CartaArrastrable>();
        }

        if (arrastrableOrigen != null)
        {
            arrastrableDestino.imagenRectangular = arrastrableOrigen.imagenRectangular;
            arrastrableDestino.imagenCircular = arrastrableOrigen.imagenCircular;
        }

        arrastrableDestino.padreOriginal = padreSlot;

        Vector2 tamanoSlot = ObtenerTamanoSlot(padreSlot);
        arrastrableDestino.CambiarApariencia(false, tamanoSlot);

        return cartaGO;
    }

    private Vector2 ObtenerTamanoSlot(Transform padreSlot)
    {
        if (gridLayout != null)
        {
            return gridLayout.cellSize;
        }

        RectTransform slotRect = padreSlot.GetComponent<RectTransform>();
        return slotRect != null ? slotRect.sizeDelta : new Vector2(52f, 78f);
    }

    private static void CopiarAtributos(AtributosCarta origen, AtributosCarta destino)
    {
        destino.idCarta = origen.idCarta;
        destino.nivelCarta = Mathf.Max(1, origen.nivelCarta);
        destino.nombreCarta = origen.nombreCarta;
        destino.descripcion = origen.descripcion;
        destino.tipo = origen.tipo;
        destino.efecto = origen.efecto;
        destino.tagsPropios = origen.tagsPropios != null
            ? new List<AtributosCarta.TagCarta>(origen.tagsPropios)
            : new List<AtributosCarta.TagCarta>();
        destino.tagsRequeridos = origen.tagsRequeridos != null
            ? new List<AtributosCarta.TagCarta>(origen.tagsRequeridos)
            : new List<AtributosCarta.TagCarta>();
        destino.porcentajeDanoExtra = origen.porcentajeDanoExtra;
        destino.proyectilesExtra = origen.proyectilesExtra;
        destino.porcentajeVidaExtra = origen.porcentajeVidaExtra;
        destino.velocidadAtaqueExtra = origen.velocidadAtaqueExtra;
        destino.reduccionCooldownExtra = origen.reduccionCooldownExtra;
        destino.AsegurarIdCarta();
        destino.ActualizarEtiquetaNivel();
    }

    private void ConfigurarBotonesPaginacion()
    {
        if (botonAnterior != null)
        {
            botonAnterior.onClick.RemoveListener(PaginaAnterior);
            botonAnterior.onClick.AddListener(PaginaAnterior);
        }

        if (botonSiguiente != null)
        {
            botonSiguiente.onClick.RemoveListener(PaginaSiguiente);
            botonSiguiente.onClick.AddListener(PaginaSiguiente);
        }
    }

    private void ActualizarControlesPaginacion()
    {
        if (textoIndicadorPagina != null)
        {
            textoIndicadorPagina.text = $"{paginaActual + 1} / {TotalPaginas}";
        }

        if (botonAnterior != null)
        {
            botonAnterior.interactable = paginaActual > 0;
        }

        if (botonSiguiente != null)
        {
            botonSiguiente.interactable = paginaActual < TotalPaginas - 1;
        }
    }
}

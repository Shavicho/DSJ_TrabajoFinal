using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventarioGemasManager : MonoBehaviour
{
    public static InventarioGemasManager Instance { get; private set; }

    public const int GemasPorPagina = 12;

    [Header("Referencias de UI")]
    [SerializeField] private Transform contenedorMalla;
    [SerializeField] private Button botonAnterior;
    [SerializeField] private Button botonSiguiente;
    [SerializeField] private TextMeshProUGUI textoIndicadorPagina;
    [SerializeField] private Button botonDescartar;

    [Header("Estilo de Slots")]
    [SerializeField] private Color colorFondoSlot = new Color(0.11f, 0.10f, 0.14f, 0.90f);
    [SerializeField] private Color colorBordeSlot = new Color(0.45f, 0.36f, 0.58f, 0.95f);
    [SerializeField] private Vector2 grosorBordeSlot = new Vector2(1.5f, -1.5f);

    private readonly List<SlotGema> slots = new List<SlotGema>();
    private GridLayoutGroup gridLayout;
    private int paginaActual;
    private GemaItem gemaSeleccionada;

    public int PaginaActual => paginaActual;
    public int TotalPaginas => Mathf.Max(1, Mathf.CeilToInt((float)slots.Count / GemasPorPagina));

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        if (contenedorMalla == null) contenedorMalla = transform;
        gridLayout = contenedorMalla.GetComponent<GridLayoutGroup>();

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

        if (botonDescartar != null)
        {
            botonDescartar.onClick.RemoveListener(DescartarGemaSeleccionada);
            botonDescartar.onClick.AddListener(DescartarGemaSeleccionada);

            DescartarGemaDropZone dropZone = botonDescartar.GetComponent<DescartarGemaDropZone>();
            if (dropZone == null)
            {
                dropZone = botonDescartar.gameObject.AddComponent<DescartarGemaDropZone>();
            }
            dropZone.Configurar(this);
        }

        RecolectarSlotsExistentes();
        AsegurarPaginaCompletaInicial();
        MostrarPagina(0);
    }

    public void SeleccionarGema(GemaItem gema)
    {
        gemaSeleccionada = gema;
        ActualizarEstadoBotonDescartar();
    }

    public void DescartarGemaSeleccionada()
    {
        if (gemaSeleccionada == null) return;
        DescartarGema(gemaSeleccionada);
    }

    public void DescartarGema(GemaItem gema)
    {
        if (gema == null) return;
        if (gemaSeleccionada == gema) gemaSeleccionada = null;

        if (CartaTooltipUI.Instance != null)
        {
            CartaTooltipUI.Instance.Ocultar(gema);
        }

        gema.transform.SetParent(null);
        Destroy(gema.gameObject);

        AmuletoManager.Instance?.RecalcularStats();
        ActualizarEstadoBotonDescartar();
    }

    public void AgregarGema(DatosGema datos)
    {
        if (datos == null) return;

        SlotCarta_EnsureSlots();

        SlotGema slotLibre = ObtenerPrimerSlotLibre();
        if (slotLibre == null)
        {
            slotLibre = CrearPaginaNueva();
        }

        if (slotLibre == null) return;

        GameObject gemaGO = new GameObject($"Gema_{datos.color}_{datos.ObtenerRomanoGrado()}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup), typeof(GemaItem));
        gemaGO.layer = contenedorMalla.gameObject.layer;
        gemaGO.transform.SetParent(slotLibre.transform, false);

        GemaItem item = gemaGO.GetComponent<GemaItem>();
        item.padreOriginal = slotLibre.transform;
        item.Configurar(datos);
        item.AjustarTamanoASlot(slotLibre.GetComponent<RectTransform>());

        int indiceSlot = slots.IndexOf(slotLibre);
        if (indiceSlot >= 0)
        {
            MostrarPagina(indiceSlot / GemasPorPagina);
        }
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
        int totalPaginas = TotalPaginas;
        paginaActual = Mathf.Clamp(indicePagina, 0, totalPaginas - 1);

        int inicio = paginaActual * GemasPorPagina;
        int fin = inicio + GemasPorPagina;

        for (int i = 0; i < slots.Count; i++)
        {
            if (slots[i] != null)
            {
                slots[i].gameObject.SetActive(i >= inicio && i < fin);
            }
        }

        ActualizarControlesPaginacion(totalPaginas);
    }

    private void SlotCarta_EnsureSlots()
    {
        if (slots.Count == 0)
        {
            RecolectarSlotsExistentes();
            AsegurarPaginaCompletaInicial();
        }
    }

    private void RecolectarSlotsExistentes()
    {
        slots.Clear();
        for (int i = 0; i < contenedorMalla.childCount; i++)
        {
            Transform hijo = contenedorMalla.GetChild(i);
            SlotGema slot = hijo.GetComponent<SlotGema>();
            if (slot != null && !slot.esEngarceAmuleto)
            {
                AplicarEstiloSlot(slot);
                slots.Add(slot);
            }
        }
    }

    private void AsegurarPaginaCompletaInicial()
    {
        int faltantes = GemasPorPagina - (slots.Count % GemasPorPagina);
        if (slots.Count == 0 || faltantes < GemasPorPagina)
        {
            int cantidadACrear = slots.Count == 0 ? GemasPorPagina : faltantes;
            for (int i = 0; i < cantidadACrear; i++)
            {
                CrearSlotVacio(slots.Count + 1);
            }
        }
    }

    private SlotGema CrearPaginaNueva()
    {
        SlotGema primerSlotNuevo = null;
        for (int i = 0; i < GemasPorPagina; i++)
        {
            SlotGema nuevoSlot = CrearSlotVacio(slots.Count + 1);
            if (i == 0) primerSlotNuevo = nuevoSlot;
        }
        return primerSlotNuevo;
    }

    private SlotGema CrearSlotVacio(int numeroSlot)
    {
        GameObject slotGO = new GameObject($"Slot_Gema_{numeroSlot}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(SlotGema));
        slotGO.layer = contenedorMalla.gameObject.layer;
        slotGO.transform.SetParent(contenedorMalla, false);

        RectTransform rt = slotGO.GetComponent<RectTransform>();
        rt.localScale = Vector3.one;
        if (gridLayout != null)
        {
            rt.sizeDelta = gridLayout.cellSize;
        }

        SlotGema slot = slotGO.GetComponent<SlotGema>();
        slot.esEngarceAmuleto = false;

        AplicarEstiloSlot(slot);
        slots.Add(slot);
        return slot;
    }

    private void AplicarEstiloSlot(SlotGema slot)
    {
        Image img = slot.GetComponent<Image>();
        if (img != null)
        {
            img.color = colorFondoSlot;
            img.raycastTarget = true;
        }

        Outline outline = slot.GetComponent<Outline>();
        if (outline == null) outline = slot.gameObject.AddComponent<Outline>();
        outline.effectColor = colorBordeSlot;
        outline.effectDistance = grosorBordeSlot;
        outline.useGraphicAlpha = false;
    }

    private SlotGema ObtenerPrimerSlotLibre()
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

    private void ActualizarControlesPaginacion(int totalPaginas)
    {
        if (textoIndicadorPagina != null)
        {
            textoIndicadorPagina.text = $"{paginaActual + 1} / {totalPaginas}";
        }

        if (botonAnterior != null) botonAnterior.interactable = paginaActual > 0;
        if (botonSiguiente != null) botonSiguiente.interactable = paginaActual < totalPaginas - 1;
        ActualizarEstadoBotonDescartar();
    }

    private void ActualizarEstadoBotonDescartar()
    {
        if (botonDescartar != null)
        {
            botonDescartar.interactable = gemaSeleccionada != null;
        }
    }
}

public class DescartarGemaDropZone : MonoBehaviour, IDropHandler
{
    private InventarioGemasManager manager;

    public void Configurar(InventarioGemasManager m)
    {
        manager = m;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null || manager == null) return;
        GemaItem gema = eventData.pointerDrag.GetComponent<GemaItem>();
        if (gema != null)
        {
            manager.DescartarGema(gema);
        }
    }
}

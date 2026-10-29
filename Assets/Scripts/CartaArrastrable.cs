using UnityEngine;
using UnityEngine.UI; // IMPORTANTE: Necesario para usar 'Image' y 'Sprite'
using UnityEngine.EventSystems;

public class CartaArrastrable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Apariencia de la Carta")]
    public Sprite imagenRectangular;
    public Sprite imagenCircular;

    [HideInInspector] public Transform padreOriginal;
    private CanvasGroup canvasGroup;
    private Transform canvasPrincipal;
    private Image miImagen; // Referencia a la imagen visual de la carta

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvasPrincipal = canvas.transform;

        miImagen = GetComponent<Image>(); // Obtenemos el componente Image al iniciar
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        padreOriginal = transform.parent;
        
        if (canvasPrincipal != null)
        {
            transform.SetParent(canvasPrincipal);
        }
        
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(padreOriginal);
        transform.localPosition = Vector3.zero; 
        transform.localScale = Vector3.one; 
        transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = true;
    }

    // NUEVO MÉTODO: Cambia el sprite dependiendo de dónde se soltó
    public void CambiarApariencia(bool enSello, Vector2 tamañoSlot)
    {
        if (miImagen != null)
        {
            miImagen.sprite = enSello ? imagenCircular : imagenRectangular;
        }

        // Al quitar la condición, la carta siempre adoptará el tamaño exacto del slot actual (sea sello o inventario)
        GetComponent<RectTransform>().sizeDelta = tamañoSlot;
    }
}
using UnityEngine;
using UnityEngine.EventSystems;

public class CartaArrastrable : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [HideInInspector] public Transform padreOriginal;
    private CanvasGroup canvasGroup;
    private Transform canvasPrincipal; // NUEVO: Para no sacar la carta de la UI

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        // Buscamos el Canvas de tu inventario para usarlo de "zona de arrastre"
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvasPrincipal = canvas.transform;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        padreOriginal = transform.parent;
        
        // La movemos al Canvas principal, NO al transform.root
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
        // Regresa a su padre original
        transform.SetParent(padreOriginal);

        // Resetea su posición y escala
        transform.localPosition = Vector3.zero; 
        transform.localScale = Vector3.one; 
        
        // NUEVA LÍNEA: Fuerza a la carta a ser el último objeto en la lista del padre,
        // lo que obliga a Unity a dibujarla por encima de cualquier fondo o máscara.
        transform.SetAsLastSibling();

        canvasGroup.blocksRaycasts = true;
    }
}
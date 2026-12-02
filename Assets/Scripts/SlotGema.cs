using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SlotGema : MonoBehaviour, IDropHandler
{
    public bool esEngarceAmuleto = false;

    public GemaItem ObtenerGemaEquipada()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            GemaItem gema = transform.GetChild(i).GetComponent<GemaItem>();
            if (gema != null) return gema;
        }
        return null;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null) return;

        GemaItem gemaArrastrada = eventData.pointerDrag.GetComponent<GemaItem>();
        if (gemaArrastrada == null) return;

        Transform origen = gemaArrastrada.padreOriginal;
        if (origen == null || origen == transform) return;

        GemaItem gemaExistente = ObtenerGemaEquipada();
        if (gemaExistente != null && gemaExistente != gemaArrastrada)
        {
            gemaExistente.padreOriginal = origen;
            gemaExistente.transform.SetParent(origen, false);
            gemaExistente.AjustarTamanoASlot(origen.GetComponent<RectTransform>());
            gemaExistente.transform.SetAsLastSibling();
        }

        gemaArrastrada.padreOriginal = transform;
        gemaArrastrada.transform.SetParent(transform, false);
        gemaArrastrada.AjustarTamanoASlot(GetComponent<RectTransform>());
        gemaArrastrada.transform.SetAsLastSibling();

        AmuletoManager.Instance?.RecalcularStats();
    }
}

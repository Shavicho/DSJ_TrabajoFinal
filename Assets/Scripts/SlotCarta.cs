using UnityEngine;
using UnityEngine.EventSystems;

public class SlotCarta : MonoBehaviour, IDropHandler
{
    public bool esSlotDeSello = true; // True para los círculos del sello, False para el Inventario

    public void OnDrop(PointerEventData eventData)
    {
        GameObject cartaArrastrada = eventData.pointerDrag;
        if (cartaArrastrada != null)
        {
            CartaArrastrable carta = cartaArrastrada.GetComponent<CartaArrastrable>();
            if (carta != null)
            {
                // Si es un slot del sello, verificamos que esté vacío
                if (esSlotDeSello && transform.childCount > 0)
                {
                    return; 
                }

                // El slot acepta la carta
                carta.padreOriginal = transform;
                cartaArrastrada.transform.SetParent(transform, false);
                cartaArrastrada.transform.localPosition = Vector3.zero;
                cartaArrastrada.transform.localScale = Vector3.one;
                cartaArrastrada.transform.SetAsLastSibling();

                // NUEVO: Le enviamos a la carta la confirmación y el tamaño de este slot
                Vector2 tamañoDeEsteSlot = GetComponent<RectTransform>().sizeDelta;
                carta.CambiarApariencia(esSlotDeSello, tamañoDeEsteSlot);

                if (esSlotDeSello)
                {
                    BarraHabilidadesHUD hud = FindAnyObjectByType<BarraHabilidadesHUD>();
                    if (hud != null) hud.ActualizarBarra();
                }
            }
        }
    }
}
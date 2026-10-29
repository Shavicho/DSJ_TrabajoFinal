using UnityEngine;
using UnityEngine.EventSystems;

public class SlotCarta : MonoBehaviour, IDropHandler
{
    public bool esSlotDeSello = true; // True para los círculos del sello, False para la Malla inferior

    public void OnDrop(PointerEventData eventData)
    {
        // Verificamos si lo que soltamos tiene el script de CartaArrastrable
        GameObject cartaArrastrada = eventData.pointerDrag;
        if (cartaArrastrada != null)
        {
            CartaArrastrable carta = cartaArrastrada.GetComponent<CartaArrastrable>();
            if (carta != null)
            {
                // Si es un slot del sello, solo puede tener 1 carta adentro
                if (esSlotDeSello && transform.childCount > 0)
                {
                    return; // Ya hay una carta aquí, no hacemos nada
                }

                // El slot acepta la carta, así que se convierte en su nuevo padre
                carta.padreOriginal = transform;
            }
        }
    }
}
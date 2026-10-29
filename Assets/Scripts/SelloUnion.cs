using System.Collections.Generic;
using UnityEngine;

public class SelloUnion : MonoBehaviour
{
    [Header("Arrastra tus slots aquí desde la Jerarquía")]
    public Transform slotCentral; // Para el hechizo base
    public Transform[] slotsExteriores; // Para los modificadores

    // Busca qué carta hay en el centro
    public AtributosCarta ObtenerHechizoBase()
    {
        if (slotCentral.childCount > 0)
        {
            return slotCentral.GetChild(0).GetComponent<AtributosCarta>();
        }
        return null; // No hay hechizo base
    }

    // Suma todos los modificadores de los anillos exteriores
    public void CalcularModificadores(out float dañoExtraTotal, out int proyectilesExtraTotal)
    {
        dañoExtraTotal = 0f;
        proyectilesExtraTotal = 0;

        foreach (Transform slot in slotsExteriores)
        {
            if (slot.childCount > 0)
            {
                AtributosCarta carta = slot.GetChild(0).GetComponent<AtributosCarta>();
                if (carta != null && carta.tipo == AtributosCarta.TipoDeCarta.Modificador)
                {
                    dañoExtraTotal += carta.dañoExtra;
                    proyectilesExtraTotal += carta.proyectilesExtra;
                }
            }
        }
    }
}
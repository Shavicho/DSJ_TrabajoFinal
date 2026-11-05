using System.Collections.Generic;
using UnityEngine;

public class SelloUnion : MonoBehaviour
{
    [Header("Configuración de la hoja")]
    public KeyCode tecla = KeyCode.Q;   // tecla que activa esta hoja
    public bool desbloqueada = true;    // si la hoja aún no se consigue, desmárcala

    [Header("Arrastra TODOS tus slots del sello aquí")]
    public Transform[] todosLosSlots;

    // Busca cuál de las cartas es la principal, sin importar dónde se encuentre
    public AtributosCarta ObtenerHechizoBase()
    {
        foreach (Transform slot in todosLosSlots)
        {
            if (slot.childCount > 0)
            {
                AtributosCarta carta = slot.GetChild(0).GetComponent<AtributosCarta>();
                if (carta != null && carta.tipo == AtributosCarta.TipoDeCarta.HechizoBase)
                {
                    return carta;
                }
            }
        }
        return null; // No hay hechizo base en ningún slot
    }

    // Suma todos los modificadores, ignorando la carta base
    public void CalcularModificadores(out float dañoExtraTotal, out int proyectilesExtraTotal)
    {
        dañoExtraTotal = 0f;
        proyectilesExtraTotal = 0;

        foreach (Transform slot in todosLosSlots)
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
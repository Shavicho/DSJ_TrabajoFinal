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
        CalcularModificadores(out dañoExtraTotal, out proyectilesExtraTotal, out _, out _, out _);
    }

    // Sobrecarga que también devuelve los bonos de vida y velocidad de ataque
    public void CalcularModificadores(
        out float dañoExtraTotal,
        out int proyectilesExtraTotal,
        out float vidaExtraTotal,
        out float velocidadAtaqueExtraTotal)
    {
        CalcularModificadores(out dañoExtraTotal, out proyectilesExtraTotal, out vidaExtraTotal, out velocidadAtaqueExtraTotal, out _);
    }

    // Sobrecarga completa que filtra modificadores por tags y suma la reducción de cooldown
    public void CalcularModificadores(
        out float dañoExtraTotal,
        out int proyectilesExtraTotal,
        out float vidaExtraTotal,
        out float velocidadAtaqueExtraTotal,
        out float reduccionCooldownExtraTotal)
    {
        dañoExtraTotal = 0f;
        proyectilesExtraTotal = 0;
        vidaExtraTotal = 0f;
        velocidadAtaqueExtraTotal = 0f;
        reduccionCooldownExtraTotal = 0f;

        AtributosCarta hechizoBase = ObtenerHechizoBase();
        if (hechizoBase == null) return;

        foreach (Transform slot in todosLosSlots)
        {
            if (slot != null && slot.childCount > 0)
            {
                AtributosCarta carta = slot.GetChild(0).GetComponent<AtributosCarta>();
                if (carta != null &&
                    carta.tipo == AtributosCarta.TipoDeCarta.Modificador &&
                    ModificadorAplicaAHechizo(carta, hechizoBase))
                {
                    dañoExtraTotal += carta.dañoExtra;
                    proyectilesExtraTotal += carta.proyectilesExtra;
                    vidaExtraTotal += carta.vidaExtra;
                    velocidadAtaqueExtraTotal += carta.velocidadAtaqueExtra;
                    reduccionCooldownExtraTotal += carta.reduccionCooldownExtra;
                }
            }
        }
    }

    private bool ModificadorAplicaAHechizo(AtributosCarta modificador, AtributosCarta hechizoBase)
    {
        if (modificador.tagsRequeridos == null || modificador.tagsRequeridos.Count == 0)
            return true;

        if (modificador.tagsRequeridos.Contains(AtributosCarta.TagCarta.General))
            return true;

        if (hechizoBase.tagsPropios == null || hechizoBase.tagsPropios.Count == 0)
            return false;

        foreach (AtributosCarta.TagCarta tag in modificador.tagsRequeridos)
        {
            if (hechizoBase.tagsPropios.Contains(tag))
                return true;
        }

        return false;
    }
}
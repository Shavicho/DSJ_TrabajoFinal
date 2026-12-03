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
        if (todosLosSlots == null) return null;

        foreach (Transform slot in todosLosSlots)
        {
            if (slot == null || slot.childCount == 0) continue;

            for (int i = 0; i < slot.childCount; i++)
            {
                AtributosCarta carta = slot.GetChild(i).GetComponent<AtributosCarta>();
                if (carta != null && carta.tipo == AtributosCarta.TipoDeCarta.HechizoBase)
                {
                    return carta;
                }
            }
        }
        return null; // No hay hechizo base en ningún slot
    }

    // Suma todos los modificadores, ignorando la carta base
    public void CalcularModificadores(out float porcentajeDanoTotal, out int proyectilesExtraTotal)
    {
        CalcularModificadores(out porcentajeDanoTotal, out proyectilesExtraTotal, out _, out _, out _);
    }

    // Sobrecarga que también devuelve los bonos de vida y velocidad de ataque
    public void CalcularModificadores(
        out float porcentajeDanoTotal,
        out int proyectilesExtraTotal,
        out float porcentajeVidaTotal,
        out float velocidadAtaqueExtraTotal)
    {
        CalcularModificadores(out porcentajeDanoTotal, out proyectilesExtraTotal, out porcentajeVidaTotal, out velocidadAtaqueExtraTotal, out _);
    }

    // Sobrecarga completa que suma el bono por nivel del HechizoBase y los modificadores compatibles por tags
    public void CalcularModificadores(
        out float porcentajeDanoTotal,
        out int proyectilesExtraTotal,
        out float porcentajeVidaTotal,
        out float velocidadAtaqueExtraTotal,
        out float reduccionCooldownExtraTotal)
    {
        CalcularModificadores(
            out porcentajeDanoTotal,
            out proyectilesExtraTotal,
            out porcentajeVidaTotal,
            out velocidadAtaqueExtraTotal,
            out reduccionCooldownExtraTotal,
            out _);
    }

    // Sobrecarga completa incluyendo área extra
    public void CalcularModificadores(
        out float porcentajeDanoTotal,
        out int proyectilesExtraTotal,
        out float porcentajeVidaTotal,
        out float velocidadAtaqueExtraTotal,
        out float reduccionCooldownExtraTotal,
        out float porcentajeAreaTotal)
    {
        porcentajeDanoTotal = 0f;
        proyectilesExtraTotal = 0;
        porcentajeVidaTotal = 0f;
        velocidadAtaqueExtraTotal = 0f;
        reduccionCooldownExtraTotal = 0f;
        porcentajeAreaTotal = 0f;

        AtributosCarta hechizoBase = ObtenerHechizoBase();
        if (hechizoBase == null) return;

        porcentajeDanoTotal += hechizoBase.ObtenerPorcentajeDanoEfectivo();
        porcentajeVidaTotal += hechizoBase.ObtenerPorcentajeVidaEfectivo();

        foreach (Transform slot in todosLosSlots)
        {
            if (slot != null && slot.childCount > 0)
            {
                AtributosCarta carta = slot.GetChild(0).GetComponent<AtributosCarta>();
                if (carta != null &&
                    carta.tipo == AtributosCarta.TipoDeCarta.Modificador &&
                    ModificadorAplicaAHechizo(carta, hechizoBase))
                {
                    porcentajeDanoTotal += carta.ObtenerPorcentajeDanoEfectivo();
                    proyectilesExtraTotal += carta.proyectilesExtra;
                    porcentajeVidaTotal += carta.ObtenerPorcentajeVidaEfectivo();
                    velocidadAtaqueExtraTotal += carta.velocidadAtaqueExtra;
                    reduccionCooldownExtraTotal += carta.reduccionCooldownExtra;
                    porcentajeAreaTotal += carta.ObtenerPorcentajeAreaEfectivo();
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
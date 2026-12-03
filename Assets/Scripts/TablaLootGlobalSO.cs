using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EntradaLoot
{
    public string idCarta;
    public string nombreMostrar;
    public AtributosCarta.TipoDeCarta tipoCarta = AtributosCarta.TipoDeCarta.Modificador;
    public AtributosCarta.TipoEfecto efecto = AtributosCarta.TipoEfecto.DanoAumentado;
    public Color colorRareza = new Color(1f, 0.65f, 0.15f, 1f);
    public float porcentajeDanoBase;
    public float porcentajeVidaBase;
    public int proyectilesExtra;
    public float velocidadAtaqueExtra;
    public float reduccionCooldownExtra;
    public float porcentajeAreaBase;
    public List<AtributosCarta.TagCarta> tagsPropios = new List<AtributosCarta.TagCarta>();
    public List<AtributosCarta.TagCarta> tagsRequeridos = new List<AtributosCarta.TagCarta>();
    public Sprite imagenRectangular;
    public Sprite imagenCircular;
    [TextArea] public string descripcion;
}

[CreateAssetMenu(fileName = "TablaLootGlobal", menuName = "Loot/Tabla Loot Global")]
public class TablaLootGlobalSO : ScriptableObject
{
    public List<EntradaLoot> cartasDroppables = new List<EntradaLoot>();
}

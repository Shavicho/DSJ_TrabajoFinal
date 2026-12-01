using System.Collections.Generic;
using UnityEngine;

public class AtributosCarta : MonoBehaviour
{
    public enum TipoDeCarta { HechizoBase, Modificador }
    public enum TipoEfecto { BolaDeFuego, Rayo, Multiproyectil, DanoAumentado, Piroclasto, InvocarZombie }
    public enum TagCarta { General, Fuego, Proyectil, Invocacion, Area, Hielo, Naturaleza }

    [Header("Configuración de la Carta")]
    public string nombreCarta;
    [TextArea] public string descripcion;
    public TipoDeCarta tipo;
    public TipoEfecto efecto;

    [Header("Tags de Compatibilidad")]
    public List<TagCarta> tagsPropios = new List<TagCarta>();
    public List<TagCarta> tagsRequeridos = new List<TagCarta>();

    [Header("Valores del Modificador")]
    public float dañoExtra = 0f;
    public int proyectilesExtra = 0;
    public float vidaExtra = 0f;
    public float velocidadAtaqueExtra = 0f;
    public float reduccionCooldownExtra = 0f;
}
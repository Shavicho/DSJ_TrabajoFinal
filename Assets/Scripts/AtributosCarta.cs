using UnityEngine;

public class AtributosCarta : MonoBehaviour
{
    public enum TipoDeCarta { HechizoBase, Modificador }
    public enum TipoEfecto { BolaDeFuego, Rayo, Multiproyectil, DanoAumentado }

    [Header("Configuración de la Carta")]
    public TipoDeCarta tipo;
    public TipoEfecto efecto;

    [Header("Valores del Modificador")]
    public float dañoExtra = 0f;
    public int proyectilesExtra = 0;
}
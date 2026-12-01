using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Actualiza los 4 huecos de habilidades en HUD_Group leyendo las 4 hojas de GestorHechizos.
/// </summary>
public class BarraHabilidadesHUD : MonoBehaviour
{
    [System.Serializable]
    public struct HuecoHabilidadUI
    {
        public Image iconoCarta;
        public Text textoTecla;
    }

    [Header("Referencias")]
    [SerializeField] private GestorHechizos gestorHechizos;
    [SerializeField] private HuecoHabilidadUI[] huecos = new HuecoHabilidadUI[4];

    void Start()
    {
        if (gestorHechizos == null)
        {
            gestorHechizos = FindAnyObjectByType<GestorHechizos>(FindObjectsInactive.Include);
        }
        ActualizarBarra();
    }

    void OnEnable()
    {
        ActualizarBarra();
    }

    void Update()
    {
        ActualizarBarra();
    }

    public void ActualizarBarra()
    {
        if (gestorHechizos == null || gestorHechizos.Hojas == null || huecos == null) return;

        SelloUnion[] hojas = gestorHechizos.Hojas;
        int count = Mathf.Min(huecos.Length, hojas.Length);

        for (int i = 0; i < count; i++)
        {
            HuecoHabilidadUI hueco = huecos[i];
            SelloUnion hoja = hojas[i];

            if (hueco.textoTecla != null && hoja != null)
            {
                hueco.textoTecla.text = FormatearTecla(hoja.tecla);
            }

            if (hueco.iconoCarta == null) continue;

            AtributosCarta cartaBase = hoja != null ? hoja.ObtenerHechizoBase() : null;
            Sprite spriteCarta = ObtenerSpriteRectangular(cartaBase);

            if (cartaBase != null && spriteCarta != null)
            {
                hueco.iconoCarta.sprite = spriteCarta;
                hueco.iconoCarta.enabled = true;
                if (hueco.textoTecla != null) hueco.textoTecla.color = new Color(0.98f, 0.92f, 0.72f, 1f);
            }
            else
            {
                hueco.iconoCarta.sprite = null;
                hueco.iconoCarta.enabled = false;
                if (hueco.textoTecla != null) hueco.textoTecla.color = new Color(0.65f, 0.65f, 0.70f, 0.75f);
            }
        }
    }

    private static Sprite ObtenerSpriteRectangular(AtributosCarta carta)
    {
        if (carta == null) return null;

        CartaArrastrable arrastrable = carta.GetComponent<CartaArrastrable>();
        if (arrastrable != null && arrastrable.imagenRectangular != null)
            return arrastrable.imagenRectangular;

        Image img = carta.GetComponent<Image>();
        return img != null ? img.sprite : null;
    }

    private static string FormatearTecla(KeyCode tecla)
    {
        return tecla.ToString();
    }
}

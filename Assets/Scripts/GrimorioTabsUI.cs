using UnityEngine;
using UnityEngine.UI;

public class GrimorioTabsUI : MonoBehaviour
{
    [Header("Botones de Pestaña Superior")]
    [SerializeField] private Button botonHechizos;
    [SerializeField] private Button botonAmuleto;

    [Header("Vista Hechizos")]
    [SerializeField] private GameObject[] objetosVistaHechizos;
    [SerializeField] private SelloTabsUI selloTabsUI;

    [Header("Vista Amuleto")]
    [SerializeField] private GameObject panelAmuleto;

    [Header("Colores de Pestaña")]
    [SerializeField] private Color colorActivo = new Color(0.95f, 0.78f, 0.35f, 1f);
    [SerializeField] private Color colorInactivo = new Color(0.55f, 0.55f, 0.62f, 1f);

    private bool mostrandoAmuleto;

    void Awake()
    {
        Image imgFondo = GetComponent<Image>();
        if (imgFondo != null) imgFondo.raycastTarget = false;

        if (botonHechizos != null)
        {
            botonHechizos.onClick.RemoveListener(MostrarHechizos);
            botonHechizos.onClick.AddListener(MostrarHechizos);
        }

        if (botonAmuleto != null)
        {
            botonAmuleto.onClick.RemoveListener(MostrarAmuleto);
            botonAmuleto.onClick.AddListener(MostrarAmuleto);
        }
    }

    void OnEnable()
    {
        ActualizarVistas();
    }

    public void MostrarHechizos()
    {
        mostrandoAmuleto = false;
        ActualizarVistas();
        if (selloTabsUI != null)
        {
            selloTabsUI.SeleccionarSelloActual();
        }
    }

    public void MostrarAmuleto()
    {
        mostrandoAmuleto = true;
        ActualizarVistas();
    }

    private void ActualizarVistas()
    {
        if (objetosVistaHechizos != null)
        {
            for (int i = 0; i < objetosVistaHechizos.Length; i++)
            {
                if (objetosVistaHechizos[i] != null)
                {
                    objetosVistaHechizos[i].SetActive(!mostrandoAmuleto);
                }
            }
        }

        if (!mostrandoAmuleto && selloTabsUI != null)
        {
            selloTabsUI.SeleccionarSelloActual();
        }

        if (panelAmuleto != null)
        {
            panelAmuleto.SetActive(mostrandoAmuleto);
        }

        if (botonHechizos != null && botonHechizos.targetGraphic != null)
        {
            botonHechizos.targetGraphic.color = mostrandoAmuleto ? colorInactivo : colorActivo;
        }

        if (botonAmuleto != null && botonAmuleto.targetGraphic != null)
        {
            botonAmuleto.targetGraphic.color = mostrandoAmuleto ? colorActivo : colorInactivo;
        }
    }
}

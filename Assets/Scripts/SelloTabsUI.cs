using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla las 4 pestañas de sellos (Q, W, E, R) dentro de Hoja_Principal,
/// alternando qué Sello_X está visible y resaltando la pestaña activa.
/// </summary>
public class SelloTabsUI : MonoBehaviour
{
    [Header("Sellos y Pestañas (Q, W, E, R)")]
    [SerializeField] private SelloUnion[] sellos = new SelloUnion[4];
    [SerializeField] private Button[] botonesTab = new Button[4];

    [Header("Colores de Pestaña")]
    [SerializeField] private Color colorTabActivo = new Color(0.76f, 0.58f, 0.24f, 1f);
    [SerializeField] private Color colorTabInactivo = new Color(0.18f, 0.17f, 0.22f, 0.95f);
    [SerializeField] private Color colorTextoActivo = new Color(0.10f, 0.08f, 0.05f, 1f);
    [SerializeField] private Color colorTextoInactivo = new Color(0.86f, 0.84f, 0.80f, 1f);

    private int indiceActivo = 0;

    void Awake()
    {
        for (int i = 0; i < botonesTab.Length; i++)
        {
            if (botonesTab[i] == null) continue;
            int idx = i;
            botonesTab[i].onClick.RemoveAllListeners();
            botonesTab[i].onClick.AddListener(() => SeleccionarSello(idx));
        }

        SeleccionarSello(0);
    }

    void Start()
    {
        SeleccionarSello(indiceActivo);
    }

    public void SeleccionarSelloActual()
    {
        SeleccionarSello(indiceActivo);
    }

    public void SeleccionarSello(int indice)
    {
        if (sellos == null || sellos.Length == 0) return;
        indiceActivo = Mathf.Clamp(indice, 0, sellos.Length - 1);

        for (int i = 0; i < sellos.Length; i++)
        {
            if (sellos[i] != null)
            {
                Image imgSello = sellos[i].GetComponent<Image>();
                if (imgSello != null) imgSello.raycastTarget = false;
                sellos[i].gameObject.SetActive(i == indiceActivo);
            }
        }

        for (int i = 0; i < botonesTab.Length; i++)
        {
            if (botonesTab[i] == null) continue;
            bool activo = (i == indiceActivo);

            Image img = botonesTab[i].GetComponent<Image>();
            if (img != null) img.color = activo ? colorTabActivo : colorTabInactivo;

            Text txt = botonesTab[i].GetComponentInChildren<Text>(true);
            if (txt != null)
            {
                txt.color = activo ? colorTextoActivo : colorTextoInactivo;
                txt.fontStyle = activo ? FontStyle.Bold : FontStyle.Normal;
            }
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Barra de vida superior estilo Diablo para el Jefe de cada 5 pisos.
/// </summary>
public class BossHealthBarUI : MonoBehaviour
{
    public static BossHealthBarUI Instance { get; private set; }

    [Header("Referencias UI")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI textoTitulo;
    [SerializeField] private Image barraRelleno;
    [SerializeField] private TextMeshProUGUI textoVida;

    [Header("Animación")]
    [SerializeField] private float velocidadSuavizado = 8f;

    private float fillObjetivo = 1f;

    public static BossHealthBarUI ObtenerOInstanciar()
    {
        if (Instance != null) return Instance;
        Instance = FindAnyObjectByType<BossHealthBarUI>(FindObjectsInactive.Include);
        return Instance;
    }

    void Awake()
    {
        Instance = this;
        if (panel == null) panel = gameObject;
        if (barraRelleno != null && barraRelleno.sprite == null)
        {
            Texture2D tex = Texture2D.whiteTexture;
            barraRelleno.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }
    }

    void Update()
    {
        if (barraRelleno != null && Mathf.Abs(barraRelleno.fillAmount - fillObjetivo) > 0.001f)
        {
            barraRelleno.fillAmount = Mathf.Lerp(
                barraRelleno.fillAmount,
                fillObjetivo,
                Time.unscaledDeltaTime * velocidadSuavizado
            );
        }
    }

    public void Mostrar(string titulo, float vidaMax)
    {
        Instance = this;
        if (panel == null) panel = gameObject;

        panel.SetActive(true);
        if (textoTitulo != null)
            textoTitulo.text = titulo;

        float maxSeguro = Mathf.Max(1f, vidaMax);
        fillObjetivo = 1f;
        if (barraRelleno != null)
            barraRelleno.fillAmount = 1f;

        if (textoVida != null)
            textoVida.text = $"{Mathf.CeilToInt(maxSeguro)} / {Mathf.CeilToInt(maxSeguro)}";
    }

    public void ActualizarVida(float vidaActual, float vidaMax)
    {
        float maxSeguro = Mathf.Max(1f, vidaMax);
        float actualSeguro = Mathf.Clamp(vidaActual, 0f, maxSeguro);

        fillObjetivo = actualSeguro / maxSeguro;

        if (textoVida != null)
            textoVida.text = $"{Mathf.CeilToInt(actualSeguro)} / {Mathf.CeilToInt(maxSeguro)}";
    }

    public void Ocultar()
    {
        if (panel == null) panel = gameObject;
        if (panel != null)
            panel.SetActive(false);
    }
}

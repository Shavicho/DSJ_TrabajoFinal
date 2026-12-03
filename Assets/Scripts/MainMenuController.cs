using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private Button loadGameButton;
    [SerializeField] private Image leftMenuPanel;

    private Texture2D gradientTexture;
    private Sprite gradientSprite;

    private void Start()
    {
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;

        AplicarDegradadoPanel();

        if (loadGameButton != null)
        {
            loadGameButton.interactable = SaveSystem.ExisteGuardado();
            MenuButtonHover hover = loadGameButton.GetComponent<MenuButtonHover>();
            if (hover != null)
                hover.RefrescarEstado();
        }
    }

    private void OnDestroy()
    {
        if (gradientSprite != null)
            Destroy(gradientSprite);
        if (gradientTexture != null)
            Destroy(gradientTexture);
    }

    private void AplicarDegradadoPanel()
    {
        if (leftMenuPanel == null)
        {
            Transform panelTransform = transform.Find("LeftMenuPanel");
            if (panelTransform != null)
                leftMenuPanel = panelTransform.GetComponent<Image>();
        }

        if (leftMenuPanel == null) return;

        const int width = 256;
        gradientTexture = new Texture2D(width, 1, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        for (int x = 0; x < width; x++)
        {
            float t = x / (float)(width - 1);
            // Curva suave desde alpha ~0.82 en el borde izquierdo hasta 0 en el derecho
            float smooth = 1f - Mathf.SmoothStep(0f, 1f, t);
            float alpha = 0.82f * smooth;
            gradientTexture.SetPixel(x, 0, new Color(0.02f, 0.03f, 0.05f, alpha));
        }
        gradientTexture.Apply();

        gradientSprite = Sprite.Create(
            gradientTexture,
            new Rect(0f, 0f, width, 1f),
            new Vector2(0.5f, 0.5f)
        );

        leftMenuPanel.sprite = gradientSprite;
        leftMenuPanel.type = Image.Type.Simple;
        leftMenuPanel.color = Color.white;
    }

    public void NuevaPartida()
    {
        SaveSystem.CargarAlIniciar = false;
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void CargarPartida()
    {
        if (!SaveSystem.ExisteGuardado()) return;

        SaveSystem.CargarAlIniciar = true;
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

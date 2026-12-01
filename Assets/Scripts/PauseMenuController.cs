using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        ActualizarEstadoUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (IsPaused)
                Reanudar();
            else
                Pausar();
        }
    }

    private void OnDestroy()
    {
        IsPaused = false;
        Time.timeScale = 1f;
    }

    public void Pausar()
    {
        IsPaused = true;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f;
        GameInputState.IsUIOpen = true;
    }

    public void Reanudar()
    {
        IsPaused = false;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        ActualizarEstadoUI();
    }

    public void GuardarPartida()
    {
        Debug.Log("Guardar Partida (pendiente de implementar en JSON).");
    }

    public void CargarPartida()
    {
        Debug.Log("Cargar Partida (pendiente de implementar en JSON).");
    }

    public void VolverAlMenu()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void ActualizarEstadoUI()
    {
        bool inventoryOpen = inventoryPanel != null && inventoryPanel.activeSelf;
        GameInputState.IsUIOpen = IsPaused || inventoryOpen;
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenuController : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private Button loadGameButton;
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private string gameSceneName = "SampleScene";

    private void Start()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        if (pauseMenuPanel != null)
            pauseMenuPanel.SetActive(false);
        ActualizarEstadoUI();
        ActualizarBotonCargar();
    }

    private void Update()
    {
        if (GameOverUI.EstaAbiertoGlobal) return;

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
        ActualizarBotonCargar();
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
        GeneradorNivel generador = FindAnyObjectByType<GeneradorNivel>();
        GameObject jugadorObj = GameObject.FindWithTag("Player");
        if (jugadorObj == null && generador != null && generador.jugador != null)
            jugadorObj = generador.jugador.gameObject;

        if (jugadorObj == null)
        {
            Debug.LogWarning("No se encontró al jugador para guardar la partida.");
            return;
        }

        PlayerStats stats = jugadorObj.GetComponent<PlayerStats>();
        PotionUse potions = jugadorObj.GetComponent<PotionUse>();

        SaveData data = new SaveData
        {
            seedMapa = generador != null ? generador.seed : 0,
            posX = jugadorObj.transform.position.x,
            posY = jugadorObj.transform.position.y,
            posZ = jugadorObj.transform.position.z,
            vidaActual = stats != null ? stats.CurrentHealth : 0f,
            manaActual = stats != null ? stats.CurrentMana : 0f,
            pocionesVida = potions != null ? potions.HealthPotionCount : 0,
            pocionesMana = potions != null ? potions.ManaPotionCount : 0
        };

        SaveSystem.Guardar(data);
        ActualizarBotonCargar();
    }

    public void CargarPartida()
    {
        if (!SaveSystem.ExisteGuardado()) return;

        SaveSystem.CargarAlIniciar = true;
        IsPaused = false;
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SceneManager.LoadScene(gameSceneName);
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

    private void ActualizarBotonCargar()
    {
        if (loadGameButton != null)
            loadGameButton.interactable = SaveSystem.ExisteGuardado();
    }
}

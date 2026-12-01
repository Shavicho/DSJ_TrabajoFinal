using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private Button loadGameButton;

    private void Start()
    {
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;

        if (loadGameButton != null)
            loadGameButton.interactable = SaveSystem.ExisteGuardado();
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

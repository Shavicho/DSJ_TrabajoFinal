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
            loadGameButton.interactable = false;
    }

    public void NuevaPartida()
    {
        Time.timeScale = 1f;
        GameInputState.IsUIOpen = false;
        SceneManager.LoadScene(gameSceneName);
    }

    public void CargarPartida()
    {
        Debug.Log("Cargar Partida aún no está implementado.");
    }

    public void Salir()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

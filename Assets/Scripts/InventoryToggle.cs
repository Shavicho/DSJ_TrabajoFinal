using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject hudGroup; // el contenedor de tu HUD (barras, etc.)

    void Start()
    {
        inventoryPanel.SetActive(false);
        if (hudGroup != null) hudGroup.SetActive(true);
        GameInputState.IsUIOpen = PauseMenuController.IsPaused;
    }

    void Update()
    {
        if (PauseMenuController.IsPaused) return;

        if (Input.GetKeyDown(KeyCode.I))
        {
            bool isOpening = !inventoryPanel.activeSelf;

            inventoryPanel.SetActive(isOpening);
            GameInputState.IsUIOpen = isOpening;

            if (hudGroup != null)
                hudGroup.SetActive(!isOpening); // si abre inventario, oculta HUD; y viceversa
        }
    }
}
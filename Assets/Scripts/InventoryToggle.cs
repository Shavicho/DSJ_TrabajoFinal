using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject hudGroup; // el contenedor de tu HUD (barras, etc.)

    void Start()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
        if (hudGroup != null)
            hudGroup.SetActive(true);
        GameInputState.IsUIOpen = PauseMenuController.IsPaused;
    }

    void Update()
    {
        if (HayOtroModalAbierto()) return;

        if (Input.GetKeyDown(KeyCode.I))
        {
            AlternarInventario();
        }
    }

    public void AlternarInventario()
    {
        if (HayOtroModalAbierto()) return;

        bool abrir = inventoryPanel == null || !inventoryPanel.activeSelf;
        SetInventarioAbierto(abrir);
    }

    public void AbrirInventario()
    {
        if (HayOtroModalAbierto()) return;

        SetInventarioAbierto(true);
    }

    public void CerrarInventario()
    {
        if (PauseMenuController.IsPaused || GameOverUI.EstaAbiertoGlobal) return;

        SetInventarioAbierto(false);
    }

    private void SetInventarioAbierto(bool abierto)
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(abierto);

        if (hudGroup != null)
            hudGroup.SetActive(!abierto); // si abre inventario, oculta HUD; y viceversa

        GameInputState.IsUIOpen = abierto;
    }

    private bool HayOtroModalAbierto()
    {
        if (PauseMenuController.IsPaused || GameOverUI.EstaAbiertoGlobal)
            return true;

        // Si otro modal (p. ej. PortalConfirmUI) mantiene IsUIOpen activo con el inventario cerrado
        if (inventoryPanel != null && !inventoryPanel.activeSelf && GameInputState.IsUIOpen)
            return true;

        return false;
    }
}
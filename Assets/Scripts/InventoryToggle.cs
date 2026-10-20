using UnityEngine;

public class InventoryToggle : MonoBehaviour
{
    [SerializeField] private GameObject inventoryPanel;
    [SerializeField] private GameObject hudGroup; // el contenedor de tu HUD (barras, etc.)

    void Start()
    {
        inventoryPanel.SetActive(false);
        if (hudGroup != null) hudGroup.SetActive(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.I))
        {
            bool isOpening = !inventoryPanel.activeSelf;

            inventoryPanel.SetActive(isOpening);

            if (hudGroup != null)
                hudGroup.SetActive(!isOpening); // si abre inventario, oculta HUD; y viceversa
        }
    }
}
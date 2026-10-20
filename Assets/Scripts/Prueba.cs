using UnityEngine;
using UnityEngine.UI;

public class Prueba : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Image manaFillImage;

    [Header("Valores")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float maxMana = 100f;
    [SerializeField] private float decreaseAmount = 10f;
    [SerializeField] private float decreaseInterval = 1f; // cada cuántos segundos baja

    private float currentHealth;
    private float currentMana;
    private float timer;

    void Start()
    {
        currentHealth = maxHealth;
        currentMana = maxMana;
        UpdateBars();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= decreaseInterval)
        {
            timer = 0f;

            currentHealth = Mathf.Max(0f, currentHealth - decreaseAmount);
            currentMana = Mathf.Max(0f, currentMana - decreaseAmount);

            UpdateBars();

            // Cuando ambas lleguen a 0, reinicia para poder seguir probando en loop
            if (currentHealth <= 0f && currentMana <= 0f)
            {
                currentHealth = maxHealth;
                currentMana = maxMana;
            }
        }
    }

    void UpdateBars()
    {
        healthFillImage.fillAmount = currentHealth / maxHealth;
        manaFillImage.fillAmount = currentMana / maxMana;
    }
}
using UnityEngine;
using UnityEngine.UI;

public class PlayerStats : MonoBehaviour
{
    [Header("Vida")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;

    [Header("Mana")]
    [SerializeField] private float maxMana = 100f;
    private float currentMana;

    [Header("UI")]
    [SerializeField] private Image healthFillImage;
    [SerializeField] private Image manaFillImage;

    private bool estadoRestaurado = false;

    public float CurrentHealth => currentHealth;
    public float CurrentMana => currentMana;

    void Start()
    {
        if (!estadoRestaurado)
        {
            currentHealth = maxHealth;
            currentMana = maxMana;
            UpdateUI();
        }
    }

    public void RestaurarEstado(float vida, float mana)
    {
        estadoRestaurado = true;
        currentHealth = Mathf.Clamp(vida, 0f, maxHealth);
        currentMana = Mathf.Clamp(mana, 0f, maxMana);
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, maxHealth);
        UpdateUI();

        if (currentHealth <= 0f)
        {
            Debug.Log("Jugador murió"); // luego conectamos game over
        }
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, maxHealth);
        UpdateUI();
    }

    public bool TrySpendMana(float amount)
    {
        if (currentMana < amount) return false;

        currentMana -= amount;
        UpdateUI();
        return true;
    }

    public void RestoreMana(float amount)
    {
        currentMana = Mathf.Clamp(currentMana + amount, 0f, maxMana);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthFillImage != null) healthFillImage.fillAmount = currentHealth / maxHealth;
        if (manaFillImage != null) manaFillImage.fillAmount = currentMana / maxMana;
    }
}
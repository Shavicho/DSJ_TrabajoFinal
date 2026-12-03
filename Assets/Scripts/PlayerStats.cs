using System.Collections;
using TMPro;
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
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI manaText;

    private bool estadoRestaurado = false;
    private bool estaMuerto = false;
    private float baseMaxHealth;
    private float baseMaxMana;
    private float maxHealthEfectiva;
    private float maxManaEfectiva;
    private AmuletoManager amuletoManager;
    private Animator animator;

    public float CurrentHealth => currentHealth;
    public float CurrentMana => currentMana;
    public float MaxHealth => maxHealthEfectiva > 0f ? maxHealthEfectiva : maxHealth;
    public float MaxMana => maxManaEfectiva > 0f ? maxManaEfectiva : maxMana;

    void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        baseMaxHealth = maxHealth;
        baseMaxMana = maxMana;
        maxHealthEfectiva = baseMaxHealth;
        maxManaEfectiva = baseMaxMana;
    }

    void Start()
    {
        amuletoManager = AmuletoManager.Instance != null ? AmuletoManager.Instance : GetComponent<AmuletoManager>();
        if (amuletoManager != null)
        {
            amuletoManager.OnAmuletoActualizado += RecalcularStatsAmuleto;
            RecalcularStatsAmuleto();
        }

        if (!estadoRestaurado)
        {
            currentHealth = MaxHealth;
            currentMana = MaxMana;
            UpdateUI();
        }
    }

    void OnDestroy()
    {
        if (amuletoManager != null)
        {
            amuletoManager.OnAmuletoActualizado -= RecalcularStatsAmuleto;
        }
    }

    void Update()
    {
        if (amuletoManager == null) return;

        bool cambio = false;
        if (amuletoManager.RegeneracionVida > 0f && currentHealth > 0f && currentHealth < MaxHealth)
        {
            currentHealth = Mathf.Min(MaxHealth, currentHealth + amuletoManager.RegeneracionVida * Time.deltaTime);
            cambio = true;
        }

        if (amuletoManager.RegeneracionMana > 0f && currentMana < MaxMana)
        {
            currentMana = Mathf.Min(MaxMana, currentMana + amuletoManager.RegeneracionMana * Time.deltaTime);
            cambio = true;
        }

        if (cambio)
        {
            UpdateUI();
        }
    }

    public void RecalcularStatsAmuleto()
    {
        float vidaAnterior = MaxHealth;
        float manaAnterior = MaxMana;

        if (amuletoManager != null)
        {
            maxHealthEfectiva = Mathf.Max(1f, (baseMaxHealth + amuletoManager.VidaPlana) * (1f + amuletoManager.PorcentajeVida / 100f));
            maxManaEfectiva = Mathf.Max(1f, (baseMaxMana + amuletoManager.ManaPlano) * (1f + amuletoManager.PorcentajeMana / 100f));
        }
        else
        {
            maxHealthEfectiva = baseMaxHealth;
            maxManaEfectiva = baseMaxMana;
        }

        if (currentHealth > 0f && MaxHealth > vidaAnterior)
        {
            currentHealth += (MaxHealth - vidaAnterior);
        }
        currentHealth = Mathf.Clamp(currentHealth, 0f, MaxHealth);

        if (MaxMana > manaAnterior)
        {
            currentMana += (MaxMana - manaAnterior);
        }
        currentMana = Mathf.Clamp(currentMana, 0f, MaxMana);

        UpdateUI();
    }

    public void RestaurarEstado(float vida, float mana)
    {
        estadoRestaurado = true;
        currentHealth = Mathf.Clamp(vida, 0f, MaxHealth);
        currentMana = Mathf.Clamp(mana, 0f, MaxMana);
        if (currentHealth > 0f) estaMuerto = false;
        UpdateUI();
    }

    public void TakeDamage(float amount)
    {
        float armaduraTotal = amuletoManager != null ? amuletoManager.ArmaduraTotal : 0f;
        float danoFinal = Mathf.Max(1f, amount * (100f / (100f + Mathf.Max(0f, armaduraTotal))));

        currentHealth = Mathf.Clamp(currentHealth - danoFinal, 0f, MaxHealth);
        UpdateUI();
        VerificarMuerte();
    }

    public void TakeDamageDirecto(float amount)
    {
        if (amount <= 0f || currentHealth <= 0f) return;

        currentHealth = Mathf.Clamp(currentHealth - amount, 0f, MaxHealth);
        UpdateUI();
        VerificarMuerte();
    }

    private void VerificarMuerte()
    {
        if (estaMuerto || currentHealth > 0f) return;
        estaMuerto = true;
        if (animator != null) animator.SetTrigger("Morir");
        StartCoroutine(MostrarGameOverConRetraso());
    }

    private IEnumerator MostrarGameOverConRetraso()
    {
        yield return new WaitForSecondsRealtime(1.2f);
        GeneradorNivel generador = FindAnyObjectByType<GeneradorNivel>();
        int pisoActual = generador != null ? generador.pisoActual : 1;
        GameOverUI.ObtenerOInstanciar().Mostrar(pisoActual);
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Clamp(currentHealth + amount, 0f, MaxHealth);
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
        currentMana = Mathf.Clamp(currentMana + amount, 0f, MaxMana);
        UpdateUI();
    }

    void UpdateUI()
    {
        if (healthFillImage != null) healthFillImage.fillAmount = MaxHealth > 0f ? currentHealth / MaxHealth : 0f;
        if (manaFillImage != null) manaFillImage.fillAmount = MaxMana > 0f ? currentMana / MaxMana : 0f;

        if (healthText != null)
        {
            healthText.text = Mathf.CeilToInt(currentHealth) + " / " + Mathf.CeilToInt(MaxHealth);
        }

        if (manaText != null)
        {
            manaText.text = Mathf.CeilToInt(currentMana) + " / " + Mathf.CeilToInt(MaxMana);
        }
    }
}
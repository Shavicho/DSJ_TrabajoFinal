using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PotionUse : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    [Header("Poción de vida")]
    [SerializeField] private float healthPotionAmount = 30f;
    [SerializeField] private float cooldownVida = 8f;
    [SerializeField] private Image overlayCooldownVida;
    [SerializeField] private TextMeshProUGUI textoTeclaVida;
    [SerializeField] private TextMeshProUGUI textoCooldownVida;

    [Header("Poción de maná")]
    [SerializeField] private float manaPotionAmount = 30f;
    [SerializeField] private float cooldownMana = 8f;
    [SerializeField] private Image overlayCooldownMana;
    [SerializeField] private TextMeshProUGUI textoTeclaMana;
    [SerializeField] private TextMeshProUGUI textoCooldownMana;

    private float ultimoUsoVida = float.NegativeInfinity;
    private float ultimoUsoMana = float.NegativeInfinity;

    public int HealthPotionCount => 0;
    public int ManaPotionCount => 0;

    public void RestaurarPociones(int vida, int mana)
    {
        // Las pócimas ahora tienen usos infinitos con cooldown; se mantiene por compatibilidad con SaveSystem.
    }

    void Start()
    {
        if (textoTeclaVida != null) textoTeclaVida.text = "1";
        if (textoTeclaMana != null) textoTeclaMana.text = "2";
        ActualizarOverlaysCooldown();
    }

    void Update()
    {
        ActualizarOverlaysCooldown();

        if (GameInputState.IsUIOpen) return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            UseHealthPotion();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            UseManaPotion();
        }
    }

    void UseHealthPotion()
    {
        if (playerStats == null) return;
        if (Time.time - ultimoUsoVida < cooldownVida) return;
        if (playerStats.CurrentHealth >= playerStats.MaxHealth) return;

        ultimoUsoVida = Time.time;
        playerStats.Heal(healthPotionAmount);
        ActualizarOverlaysCooldown();
    }

    void UseManaPotion()
    {
        if (playerStats == null) return;
        if (Time.time - ultimoUsoMana < cooldownMana) return;
        if (playerStats.CurrentMana >= playerStats.MaxMana) return;

        ultimoUsoMana = Time.time;
        playerStats.RestoreMana(manaPotionAmount);
        ActualizarOverlaysCooldown();
    }

    private void ActualizarOverlaysCooldown()
    {
        ActualizarOverlay(overlayCooldownVida, textoCooldownVida, ultimoUsoVida, cooldownVida);
        ActualizarOverlay(overlayCooldownMana, textoCooldownMana, ultimoUsoMana, cooldownMana);
    }

    private void ActualizarOverlay(Image overlay, TextMeshProUGUI textoCooldown, float ultimoUso, float cooldown)
    {
        float restante = (ultimoUso + cooldown) - Time.time;
        bool enCooldown = cooldown > 0f && restante > 0f;

        if (overlay != null)
        {
            overlay.fillAmount = enCooldown ? Mathf.Clamp01(restante / cooldown) : 0f;
        }

        if (textoCooldown != null)
        {
            textoCooldown.text = enCooldown ? Mathf.CeilToInt(restante).ToString() : string.Empty;
        }
    }
}
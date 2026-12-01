using UnityEngine;

public class PotionUse : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    [Header("Poción de vida")]
    [SerializeField] private float healthPotionAmount = 30f;
    [SerializeField] private int healthPotionCount = 3;

    [Header("Poción de maná")]
    [SerializeField] private float manaPotionAmount = 30f;
    [SerializeField] private int manaPotionCount = 3;

    public int HealthPotionCount => healthPotionCount;
    public int ManaPotionCount => manaPotionCount;

    public void RestaurarPociones(int vida, int mana)
    {
        healthPotionCount = Mathf.Max(0, vida);
        manaPotionCount = Mathf.Max(0, mana);
    }

    void Update()
    {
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
        if (healthPotionCount <= 0) return;

        healthPotionCount--;
        playerStats.Heal(healthPotionAmount);
    }

    void UseManaPotion()
    {
        if (manaPotionCount <= 0) return;

        manaPotionCount--;
        playerStats.RestoreMana(manaPotionAmount);
    }
}
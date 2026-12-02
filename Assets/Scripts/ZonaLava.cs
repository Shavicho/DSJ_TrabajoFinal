using UnityEngine;

/// <summary>
/// Zona de peligro de lava en la arena del Jefe. Inflige daño continuo directo al jugador mientras permanezca dentro.
/// </summary>
public class ZonaLava : MonoBehaviour
{
    public float danoPorSegundo = 18f;

    void OnTriggerStay(Collider other)
    {
        PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.TakeDamageDirecto(danoPorSegundo * Time.deltaTime);
        }
    }
}

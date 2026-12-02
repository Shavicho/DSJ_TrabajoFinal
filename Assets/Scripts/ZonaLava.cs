using UnityEngine;

/// <summary>
/// Zona de peligro de lava en la arena del Jefe. Inflige daño continuo directo al jugador mientras permanezca dentro.
/// </summary>
public class ZonaLava : MonoBehaviour
{
    public float danoPorSegundo = 18f;

    private Material materialLava;
    private Vector2 offsetActual;

    void Start()
    {
        MeshRenderer mr = transform.parent != null
            ? transform.parent.GetComponent<MeshRenderer>()
            : GetComponent<MeshRenderer>();

        if (mr != null)
            materialLava = mr.material;
    }

    void Update()
    {
        if (materialLava == null) return;

        offsetActual += new Vector2(0.025f, 0.018f) * Time.deltaTime;
        materialLava.mainTextureOffset = offsetActual;
        if (materialLava.HasProperty("_EmissionMap"))
            materialLava.SetTextureOffset("_EmissionMap", offsetActual);
    }

    void OnTriggerStay(Collider other)
    {
        PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.TakeDamageDirecto(danoPorSegundo * Time.deltaTime);
        }
    }
}

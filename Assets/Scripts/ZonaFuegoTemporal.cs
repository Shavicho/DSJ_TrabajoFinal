using UnityEngine;

/// <summary>
/// Área de fuego temporal en el suelo (pilares de fuego del Jefe) que inflige daño continuo
/// directo al jugador y a sus esbirros zombis mientras permanezcan dentro.
/// </summary>
public class ZonaFuegoTemporal : MonoBehaviour
{
    public float danoPorSegundo = 22f;
    public float radio = 2.2f;
    public float duracion = 5.5f;

    void Start()
    {
        SphereCollider col = GetComponent<SphereCollider>();
        if (col == null)
            col = gameObject.AddComponent<SphereCollider>();

        col.isTrigger = true;
        float escalaMax = Mathf.Max(0.01f, Mathf.Max(transform.localScale.x, transform.localScale.z));
        col.radius = radio / escalaMax;

        ParticleSystem[] sistemas = GetComponentsInChildren<ParticleSystem>(true);
        foreach (ParticleSystem ps in sistemas)
        {
            var main = ps.main;
            main.loop = true;
            if (!ps.isPlaying)
                ps.Play();
        }

        Destroy(gameObject, duracion);
    }

    void OnTriggerStay(Collider other)
    {
        float danoFrame = danoPorSegundo * Time.deltaTime;
        if (danoFrame <= 0f) return;

        PlayerStats playerStats = other.GetComponentInParent<PlayerStats>();
        if (playerStats != null)
        {
            playerStats.TakeDamageDirecto(danoFrame);
            return;
        }

        MinionHealth minion = other.GetComponentInParent<MinionHealth>();
        if (minion != null && !minion.IsDead)
        {
            minion.TakeDamage(danoFrame);
        }
    }
}

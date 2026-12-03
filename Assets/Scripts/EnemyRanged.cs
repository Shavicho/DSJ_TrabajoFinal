using UnityEngine;

public class EnemyRanged : EnemyBase
{
    [Header("Ataque a Distancia (Mago)")]
    [SerializeField] private GameObject prefabProyectil; 
    [SerializeField] private Transform puntoDisparo;

    protected override void RealizarAtaque(float distance)
    {
        Transform target = objetivoActual != null ? objetivoActual : player;
        if (distance <= damageRadius && Time.time >= lastDamageTime + damageCooldown && TieneLineaDeVision(target))
        {
            DispararProyectil();
            lastDamageTime = Time.time;
        }
    }

    // Si la distancia es menor al rango de disparo y tiene línea de visión, le avisa al padre que detenga el movimiento
    protected override bool DebeDetenerseParaAtacar(float distance)
    {
        Transform target = objetivoActual != null ? objetivoActual : player;
        return distance <= damageRadius && TieneLineaDeVision(target);
    }

    void DispararProyectil()
    {
        if (prefabProyectil == null || puntoDisparo == null) return;

        Transform target = objetivoActual != null ? objetivoActual : player;
        if (target == null) return;

        Vector3 direccion = (target.position - puntoDisparo.position).normalized;
        direccion.y = 0; 

        GameObject magia = Instantiate(prefabProyectil, puntoDisparo.position, Quaternion.LookRotation(direccion));
        
        Projectile scriptProyectil = magia.GetComponent<Projectile>();
        if (scriptProyectil != null)
        {
            scriptProyectil.Init(direccion, damageAmount, true);
        }
    }
}
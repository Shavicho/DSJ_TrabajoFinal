using UnityEngine;

// Hereda de EnemyBase en lugar de MonoBehaviour
public class EnemyMelee : EnemyBase 
{
    protected override void RealizarAtaque(float distance)
    {
        if (distance <= damageRadius && Time.time >= lastDamageTime + damageCooldown)
        {
            playerStats.TakeDamage(damageAmount);
            lastDamageTime = Time.time;

            // Activa la animación de ataque
            if (animator != null) animator.SetTrigger("Atacar");
        }
    }

    // El enemigo cuerpo a cuerpo no se detiene a pensar, sigue empujando mientras ataca
    protected override bool DebeDetenerseParaAtacar(float distance)
    {
        return false; 
    }
}
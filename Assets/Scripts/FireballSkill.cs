using UnityEngine;

public class FireballSkill : HechizoBase
{
    [Header("Bola de Fuego")]
    [SerializeField] private GameObject projectilePrefab;

    public GameObject ProjectilePrefab => projectilePrefab;
    public override AtributosCarta.TipoEfecto Efecto => AtributosCarta.TipoEfecto.BolaDeFuego;

    public override void Lanzar(float porcentajeDanoTotal, int proyectilesExtra)
    {
        float danoFinal = CalcularDanoConCritico(porcentajeDanoTotal, out bool esCritico);
        int totalProyectiles = 1 + proyectilesExtra;

        Vector3 targetPoint = GetMouseWorldPoint();
        Vector3 direction = targetPoint - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
        direction.Normalize();

        MirarHacia(direction);
        Vector3 spawnPos = transform.position + Vector3.up * 1f + direction * 0.5f;

        LanzarProyectiles(spawnPos, direction, danoFinal, totalProyectiles, esCritico);
    }

    void LanzarProyectiles(Vector3 origen, Vector3 direccionCentral, float dano, int cantidad, bool esCritico)
    {
        float anguloSeparacion = 15f;
        float anguloInicial = -((cantidad - 1) * anguloSeparacion) / 2f;

        for (int i = 0; i < cantidad; i++)
        {
            float anguloActual = anguloInicial + (i * anguloSeparacion);
            Quaternion rotacionMagia = Quaternion.LookRotation(direccionCentral) * Quaternion.Euler(0, anguloActual, 0);
            Vector3 direccionProyectil = rotacionMagia * Vector3.forward;

            GameObject proj = Instantiate(projectilePrefab, origen, rotacionMagia);
            proj.GetComponent<Projectile>().Init(direccionProyectil, dano, false, esCritico);
        }
    }
}
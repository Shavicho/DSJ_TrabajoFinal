using UnityEngine;

public class FireballSkill : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform visualModel;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private PlayerStats playerStats;
    
    [Header("Conexión al Inventario")]
    [SerializeField] private SelloUnion sello; // Arrastra aquí tu objeto Sello de la UI

    [Header("Valores de la habilidad")]
    [SerializeField] private float baseDamage = 15f;
    [SerializeField] private float manaCost = 10f;
    [SerializeField] private float cooldown = 0.5f;

    private float lastCastTime = -999f;

    void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    void Update()
    {
        if (GameInputState.IsUIOpen) return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            TryCast();
        }
    }

    void TryCast()
    {
        if (Time.time < lastCastTime + cooldown) return;

        // 1. Verificar si la Bola de Fuego está en el centro del sello
        AtributosCarta hechizoBase = sello.ObtenerHechizoBase();
        if (hechizoBase == null || hechizoBase.efecto != AtributosCarta.TipoEfecto.BolaDeFuego)
        {
            Debug.Log("Requiere la carta Bola de Fuego en el centro del sello para lanzar.");
            return;
        }

        if (!playerStats.TrySpendMana(manaCost)) return;
        lastCastTime = Time.time;

        // 2. Extraer los potenciadores de las cartas secundarias
        sello.CalcularModificadores(out float danoExtra, out int proyectilesExtra);
        
        float danoFinal = baseDamage + danoExtra;
        int totalProyectiles = 1 + proyectilesExtra;

        Vector3 targetPoint = GetMouseWorldPoint();
        Vector3 direction = targetPoint - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
        direction.Normalize();

        visualModel.rotation = Quaternion.LookRotation(direction);
        Vector3 spawnPos = transform.position + Vector3.up * 1f + direction * 0.5f;

        // 3. Lanzar los proyectiles con los modificadores aplicados
        LanzarProyectiles(spawnPos, direction, danoFinal, totalProyectiles);
    }

    void LanzarProyectiles(Vector3 origen, Vector3 direccionCentral, float dano, int cantidad)
    {
        float anguloSeparacion = 15f;
        float anguloInicial = -((cantidad - 1) * anguloSeparacion) / 2f;

        for (int i = 0; i < cantidad; i++)
        {
            float anguloActual = anguloInicial + (i * anguloSeparacion);
            Quaternion rotacionMagia = Quaternion.LookRotation(direccionCentral) * Quaternion.Euler(0, anguloActual, 0);
            Vector3 direccionProyectil = rotacionMagia * Vector3.forward;

            GameObject proj = Instantiate(projectilePrefab, origen, rotacionMagia);
            
            // Usamos el Init de tu Projectile.cs asegurando que isEnemy = false
            proj.GetComponent<Projectile>().Init(direccionProyectil, dano, false);
        }
    }

    Vector3 GetMouseWorldPoint()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            return hit.point;
        }
        return transform.position + transform.forward * 5f;
    }
}
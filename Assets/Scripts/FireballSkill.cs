using UnityEngine;

public class FireballSkill : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private Transform visualModel; // el hijo visual (PlayerVisual)
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private PlayerStats playerStats;

    [Header("Valores de la habilidad")]
    [SerializeField] private float damage = 15f;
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
        if (!playerStats.TrySpendMana(manaCost)) return;

        lastCastTime = Time.time;

        Vector3 targetPoint = GetMouseWorldPoint();
        Vector3 direction = targetPoint - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.01f) direction = transform.forward;
        direction.Normalize();

        // Rotar el modelo visual hacia el disparo
        visualModel.rotation = Quaternion.LookRotation(direction);

        // Instanciar el proyectil
        Vector3 spawnPos = transform.position + Vector3.up * 1f + direction * 0.5f;
        GameObject proj = Instantiate(projectilePrefab, spawnPos, Quaternion.LookRotation(direction));
        proj.GetComponent<Projectile>().Init(direction, damage);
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
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems; // NUEVO: Librería necesaria para detectar la interfaz (UI)

[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMove : MonoBehaviour
{
    [SerializeField] private Camera mainCamera;
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float holdMoveInterval = 0.1f; // cada cuanto recalcula destino mientras mantienes clic

    private NavMeshAgent agent;
    private float holdTimer;
    private float baseSpeed;
    private AmuletoManager amuletoManager;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (agent != null) baseSpeed = agent.speed;
        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void Start()
    {
        amuletoManager = AmuletoManager.Instance != null ? AmuletoManager.Instance : GetComponent<AmuletoManager>();
        if (amuletoManager != null)
        {
            amuletoManager.OnAmuletoActualizado += ActualizarVelocidadMovimiento;
            ActualizarVelocidadMovimiento();
        }
    }

    void OnDestroy()
    {
        if (amuletoManager != null)
        {
            amuletoManager.OnAmuletoActualizado -= ActualizarVelocidadMovimiento;
        }
    }

    public void ActualizarVelocidadMovimiento()
    {
        if (agent == null) return;
        float bonoVelocidad = amuletoManager != null ? amuletoManager.VelocidadMovimiento : 0f;
        agent.speed = baseSpeed * (1f + bonoVelocidad / 100f);
    }

    void Update()
    {
        // NUEVO: Verificamos si el ratón está sobre un elemento de UI (como tu inventario)
        // Si es así, cortamos la ejecución de la función Update aquí mismo usando "return;"
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return; 
        }

        // Clic simple: se mueve una vez al punto
        if (Input.GetMouseButtonDown(0))
        {
            MoveToMousePosition();
        }

        // Mantener presionado: recalcula el destino siguiendo el cursor
        if (Input.GetMouseButton(0))
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdMoveInterval)
            {
                MoveToMousePosition();
                holdTimer = 0f;
            }
        }
    }

    void MoveToMousePosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            agent.SetDestination(hit.point);
        }
    }

    public void MoverA(Vector3 destino)
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(destino);
        }
    }
}
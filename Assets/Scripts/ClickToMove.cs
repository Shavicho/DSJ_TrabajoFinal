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

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (mainCamera == null)
            mainCamera = Camera.main;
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
}
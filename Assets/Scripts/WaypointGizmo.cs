using UnityEngine;

// Dibuja el waypoint y la línea hacia el siguiente en la vista Scene.
// No se ve en el juego (Game), solo en el editor.
public class WaypointGizmo : MonoBehaviour
{
    public Transform siguiente; // lo asigna el GeneradorNivel

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(transform.position, 0.4f);

        if (siguiente != null)
            Gizmos.DrawLine(transform.position, siguiente.position);
    }
}
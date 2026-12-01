using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Administra los zombies invocados vivos y centraliza los parámetros de Flocking (Lab 8).
/// </summary>
public class MinionFlockManager : MonoBehaviour
{
    [Header("Radios de Flocking")]
    [SerializeField] private float cohesionDistance = 6f;
    [SerializeField] private float avoidanceDistance = 2.2f;
    [SerializeField] private float alignmentDistance = 5f;
    [SerializeField] private float obstacleDistance = 2f;

    [Header("Pesos de Flocking")]
    [SerializeField] private float cohesionWeight = 1.0f;
    [SerializeField] private float avoidanceWeight = 1.8f;
    [SerializeField] private float alignmentWeight = 1.0f;
    [SerializeField] private float obstacleWeight = 2.5f;
    [SerializeField] private float followTargetWeight = 1.5f;

    [Header("Capas")]
    [SerializeField] private LayerMask obstacleLayer;

    private readonly List<ZombieFlockUnit> zombiesVivos = new List<ZombieFlockUnit>();

    public float CohesionDistance => cohesionDistance;
    public float AvoidanceDistance => avoidanceDistance;
    public float AlignmentDistance => alignmentDistance;
    public float ObstacleDistance => obstacleDistance;

    public float CohesionWeight => cohesionWeight;
    public float AvoidanceWeight => avoidanceWeight;
    public float AlignmentWeight => alignmentWeight;
    public float ObstacleWeight => obstacleWeight;
    public float FollowTargetWeight => followTargetWeight;
    public LayerMask ObstacleLayer => obstacleLayer;

    public IReadOnlyList<ZombieFlockUnit> ZombiesVivos
    {
        get
        {
            LimpiarDestruidos();
            return zombiesVivos;
        }
    }

    public int CantidadVivos
    {
        get
        {
            LimpiarDestruidos();
            return zombiesVivos.Count;
        }
    }

    private void Awake()
    {
        if (obstacleLayer.value == 0)
        {
            int paredesLayer = LayerMask.NameToLayer("Paredes");
            if (paredesLayer >= 0)
                obstacleLayer = 1 << paredesLayer;
        }
    }

    public void RegistrarZombie(ZombieFlockUnit zombie)
    {
        LimpiarDestruidos();
        if (zombie != null && !zombiesVivos.Contains(zombie))
            zombiesVivos.Add(zombie);
    }

    public void DesregistrarZombie(ZombieFlockUnit zombie)
    {
        if (zombie != null)
            zombiesVivos.Remove(zombie);
        LimpiarDestruidos();
    }

    public ZombieFlockUnit ObtenerZombieMasAntiguo()
    {
        LimpiarDestruidos();
        return zombiesVivos.Count > 0 ? zombiesVivos[0] : null;
    }

    private void LimpiarDestruidos()
    {
        for (int i = zombiesVivos.Count - 1; i >= 0; i--)
        {
            if (zombiesVivos[i] == null)
                zombiesVivos.RemoveAt(i);
        }
    }
}

using UnityEngine;

// Molde de todos los hechizos. Cada hechizo nuevo hereda de esta clase.
public abstract class HechizoBase : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] protected Camera mainCamera;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected Transform visualModel;
    protected PlayerStats playerStats;

    [Header("Valores del hechizo")]
    [SerializeField] protected float baseDamage = 15f;
    [SerializeField] protected float manaCost = 10f;
    [SerializeField] protected float cooldown = 0.5f;

    // Qué carta (efecto) activa este hechizo
    public abstract AtributosCarta.TipoEfecto Efecto { get; }

    public const float CooldownMinimoSeguro = 0.05f;

    public float BaseDamage => baseDamage;
    public float ManaCost => manaCost;
    public float Cooldown => cooldown;
    public virtual bool EsCanalizado => false;

    public virtual void CancelarCanalizacion() { }
    public virtual float ObtenerCosteManaCanalizacionPorSegundo() => manaCost;

    public float ObtenerCooldownEfectivo(float reduccionCooldownExtra, float reduccionCooldownPorcentaje = 0f)
    {
        float baseReducido = Mathf.Max(CooldownMinimoSeguro, cooldown - reduccionCooldownExtra);
        float factor = 1f - Mathf.Clamp(reduccionCooldownPorcentaje, 0f, 75f) / 100f;
        return Mathf.Max(CooldownMinimoSeguro, baseReducido * factor);
    }

    protected float CalcularDanoConCritico(float porcentajeDanoTotal, out bool esCritico)
    {
        float danoBaseEscalado = baseDamage * Mathf.Max(0f, 1f + porcentajeDanoTotal / 100f);
        AmuletoManager amuleto = AmuletoManager.Instance;
        if (amuleto != null)
        {
            float multCritico = amuleto.CalcularMultiplicadorCritico(out esCritico);
            return danoBaseEscalado * multCritico;
        }

        esCritico = false;
        return danoBaseEscalado;
    }

    protected virtual void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
        playerStats = GetComponentInParent<PlayerStats>();
    }

    public static void AplicarRoboVidaHechizo(float danoInfligido, PlayerStats stats = null)
    {
        if (danoInfligido <= 0f) return;

        AmuletoManager amuleto = AmuletoManager.Instance;
        if (amuleto == null || amuleto.RoboVidaHechizosTotal <= 0f) return;

        if (stats == null)
        {
            GameObject jugador = GameObject.FindGameObjectWithTag("Player");
            if (jugador != null) stats = jugador.GetComponentInParent<PlayerStats>();
        }
        if (stats == null)
        {
            stats = FindAnyObjectByType<PlayerStats>();
        }

        if (stats != null)
        {
            float curacion = danoInfligido * (amuleto.RoboVidaHechizosTotal / 100f);
            if (curacion > 0f)
            {
                stats.Heal(curacion);
            }
        }
    }

    // El GestorHechizos llama a esto cuando se presiona la tecla de la hoja
    public abstract void Lanzar(float porcentajeDanoTotal, int proyectilesExtra);

    // Sobrecarga extendida para hechizos que usan vida y velocidad de ataque (ej. invocaciones)
    public virtual void Lanzar(float porcentajeDanoTotal, int proyectilesExtra, float porcentajeVidaTotal, float velocidadAtaqueExtra)
    {
        Lanzar(porcentajeDanoTotal, proyectilesExtra);
    }

    // Sobrecarga extendida con modificador de área (ej. hechizos de área / canalizados)
    public virtual void Lanzar(
        float porcentajeDanoTotal,
        int proyectilesExtra,
        float porcentajeVidaTotal,
        float velocidadAtaqueExtra,
        float porcentajeAreaTotal)
    {
        Lanzar(porcentajeDanoTotal, proyectilesExtra, porcentajeVidaTotal, velocidadAtaqueExtra);
    }

    protected Vector3 GetMouseWorldPoint()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, groundLayer))
        {
            return hit.point;
        }
        return transform.position + transform.forward * 5f;
    }

    protected void MirarHacia(Vector3 direccion)
    {
        if (direccion.sqrMagnitude > 0.0001f)
        {
            transform.rotation = Quaternion.LookRotation(direccion);
            if (visualModel != null && visualModel != transform)
                visualModel.localRotation = Quaternion.identity;
        }
    }
}
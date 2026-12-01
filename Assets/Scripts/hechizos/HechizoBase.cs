using UnityEngine;

// Molde de todos los hechizos. Cada hechizo nuevo hereda de esta clase.
public abstract class HechizoBase : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] protected Camera mainCamera;
    [SerializeField] protected LayerMask groundLayer;
    [SerializeField] protected Transform visualModel;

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

    public float ObtenerCooldownEfectivo(float reduccionCooldownExtra)
    {
        return Mathf.Max(CooldownMinimoSeguro, cooldown - reduccionCooldownExtra);
    }

    protected virtual void Awake()
    {
        if (mainCamera == null) mainCamera = Camera.main;
    }

    // El GestorHechizos llama a esto cuando se presiona la tecla de la hoja
    public abstract void Lanzar(float danoExtra, int proyectilesExtra);

    // Sobrecarga extendida para hechizos que usan vida y velocidad de ataque (ej. invocaciones)
    public virtual void Lanzar(float danoExtra, int proyectilesExtra, float vidaExtra, float velocidadAtaqueExtra)
    {
        Lanzar(danoExtra, proyectilesExtra);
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
        if (visualModel != null && direccion.sqrMagnitude > 0.0001f)
            visualModel.rotation = Quaternion.LookRotation(direccion);
    }
}
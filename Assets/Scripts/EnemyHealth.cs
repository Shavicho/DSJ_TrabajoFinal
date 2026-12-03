using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 30f;

    [Header("Configuración de Jefe")]
    [SerializeField] private bool esJefe = false;
    public bool EsJefe => esJefe;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;

    [Header("Botín (Loot)")]
    [SerializeField, Range(0f, 1f)] private float probabilidadDrop = 0.35f;
    [SerializeField, Range(0f, 1f)] private float probabilidadDropGema = 0.25f;
    [SerializeField] private TablaLootGlobalSO tablaLootGlobal;
    [SerializeField] private List<EntradaLoot> tablaLoot = new List<EntradaLoot>();

    private float currentHealth;
    private bool muerto;
    
    // Referencia al script de movimiento
    private EnemyBase guardScript;

    void Awake()
    {
        currentHealth = maxHealth;
        guardScript = GetComponent<EnemyBase>();

        if (tablaLootGlobal == null)
        {
            tablaLootGlobal = Resources.Load<TablaLootGlobalSO>("TablaLootGlobal");
        }
    }

    public void EstablecerVidaMaxima(float nuevaVidaMax)
    {
        if (nuevaVidaMax <= 0f) return;
        maxHealth = nuevaVidaMax;
        currentHealth = maxHealth;
    }

    public void AplicarMultiplicadorVida(float multVida)
    {
        if (multVida <= 0f) return;
        maxHealth *= multVida;
        currentHealth = maxHealth;
    }

    public void DesactivarLoot()
    {
        probabilidadDrop = 0f;
        probabilidadDropGema = 0f;
    }

    public void TakeDamage(float amount)
    {
        if (muerto) return;

        currentHealth -= amount;

        if (esJefe)
        {
            BossHealthBarUI barra = BossHealthBarUI.ObtenerOInstanciar();
            if (barra != null)
                barra.ActualizarVida(Mathf.Max(0f, currentHealth), maxHealth);
        }

        // Si recibe daño, se pone en modo persecución automáticamente
        if (guardScript != null)
        {
            guardScript.NotificarDanoRecibido();
        }

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    void Die()
    {
        if (muerto) return;
        muerto = true;

        if (esJefe)
        {
            BossHealthBarUI barra = BossHealthBarUI.ObtenerOInstanciar();
            if (barra != null)
                barra.Ocultar();

            SoltarLootJefe();

            GeneradorNivel generador = FindAnyObjectByType<GeneradorNivel>();
            if (generador != null)
                generador.AlDerrotarJefe();
        }
        else
        {
            SoltarLoot();
        }

        // Desactivar movimiento/colisiones y reproducir animación de muerte antes de destruir
        if (guardScript != null)
            guardScript.enabled = false;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        foreach (Collider col in GetComponentsInChildren<Collider>())
            col.enabled = false;

        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null)
            anim.SetTrigger("Morir");

        Destroy(gameObject, 1.2f);
    }

    private List<EntradaLoot> ObtenerCartasDisponibles()
    {
        if (tablaLootGlobal != null && tablaLootGlobal.cartasDroppables != null && tablaLootGlobal.cartasDroppables.Count > 0)
            return tablaLootGlobal.cartasDroppables;

        return tablaLoot;
    }

    private void CrearDropCarta(EntradaLoot elegida, Vector3 posicion, string nombreFallback = "LootDrop")
    {
        string nombreObjeto = string.IsNullOrWhiteSpace(elegida.nombreMostrar) ? nombreFallback : $"Loot_{elegida.nombreMostrar}";
        GameObject dropGO = new GameObject(nombreObjeto);
        dropGO.transform.position = posicion;

        LootDrop drop = dropGO.AddComponent<LootDrop>();
        drop.Configurar(
            elegida.idCarta,
            elegida.nombreMostrar,
            elegida.tipoCarta,
            elegida.efecto,
            elegida.colorRareza,
            elegida.porcentajeDanoBase,
            elegida.porcentajeVidaBase,
            elegida.proyectilesExtra,
            elegida.velocidadAtaqueExtra,
            elegida.reduccionCooldownExtra,
            elegida.tagsPropios,
            elegida.tagsRequeridos,
            elegida.imagenRectangular,
            elegida.imagenCircular,
            elegida.descripcion,
            elegida.porcentajeAreaBase
        );
    }

    private void SoltarLoot()
    {
        List<EntradaLoot> cartas = ObtenerCartasDisponibles();
        bool soltoCarta = false;
        if (cartas != null && cartas.Count > 0 && Random.value <= probabilidadDrop)
        {
            EntradaLoot elegida = cartas[Random.Range(0, cartas.Count)];
            if (elegida != null)
            {
                soltoCarta = true;
                CrearDropCarta(elegida, new Vector3(transform.position.x, 0f, transform.position.z));
            }
        }

        if (Random.value <= probabilidadDropGema)
        {
            GeneradorNivel generador = FindAnyObjectByType<GeneradorNivel>();
            int piso = generador != null ? generador.pisoActual : 1;
            DatosGema gema = DatosGema.GenerarAleatoria(piso);

            Vector3 offset = soltoCarta ? new Vector3(0.65f, 0f, 0.35f) : Vector3.zero;
            GameObject gemaGO = new GameObject($"Loot_{gema.ObtenerNombreCompleto()}");
            gemaGO.transform.position = new Vector3(transform.position.x, 0f, transform.position.z) + offset;

            LootDrop dropGema = gemaGO.AddComponent<LootDrop>();
            dropGema.ConfigurarGema(gema);
        }
    }

    private void SoltarLootJefe()
    {
        Vector3 centro = new Vector3(transform.position.x, 0f, transform.position.z);

        // 2 Cartas garantizadas
        List<EntradaLoot> cartas = ObtenerCartasDisponibles();
        if (cartas != null && cartas.Count > 0)
        {
            for (int i = 0; i < 2; i++)
            {
                EntradaLoot elegida = cartas[Random.Range(0, cartas.Count)];
                if (elegida == null) continue;

                float angulo = i * Mathf.PI * 0.5f;
                Vector3 offset = new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * 1.1f;
                CrearDropCarta(elegida, centro + offset, $"LootDrop_Jefe_{i + 1}");
            }
        }

        // 2 Gemas garantizadas de Grado II o Grado III
        GeneradorNivel generador = FindAnyObjectByType<GeneradorNivel>();
        int piso = generador != null ? generador.pisoActual : 5;
        for (int i = 0; i < 2; i++)
        {
            GradoGema grado = Random.value < 0.65f ? GradoGema.Grado2 : GradoGema.Grado3;
            DatosGema gema = DatosGema.GenerarDeGrado(piso, grado);

            float angulo = Mathf.PI + i * Mathf.PI * 0.5f;
            Vector3 offset = new Vector3(Mathf.Cos(angulo), 0f, Mathf.Sin(angulo)) * 1.1f;
            GameObject gemaGO = new GameObject($"Loot_{gema.ObtenerNombreCompleto()}");
            gemaGO.transform.position = centro + offset;

            LootDrop dropGema = gemaGO.AddComponent<LootDrop>();
            dropGema.ConfigurarGema(gema);
        }
    }
}
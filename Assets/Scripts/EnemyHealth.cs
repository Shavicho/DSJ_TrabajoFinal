using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [System.Serializable]
    public class EntradaLoot
    {
        public string idCarta;
        public string nombreMostrar;
        public AtributosCarta.TipoDeCarta tipoCarta = AtributosCarta.TipoDeCarta.Modificador;
        public AtributosCarta.TipoEfecto efecto = AtributosCarta.TipoEfecto.DanoAumentado;
        public Color colorRareza = new Color(1f, 0.65f, 0.15f, 1f);
        public float porcentajeDanoBase;
        public float porcentajeVidaBase;
        public int proyectilesExtra;
        public float velocidadAtaqueExtra;
        public float reduccionCooldownExtra;
        public List<AtributosCarta.TagCarta> tagsPropios = new List<AtributosCarta.TagCarta>();
        public List<AtributosCarta.TagCarta> tagsRequeridos = new List<AtributosCarta.TagCarta>();
        public Sprite imagenRectangular;
        public Sprite imagenCircular;
        [TextArea] public string descripcion;
    }

    [SerializeField] private float maxHealth = 30f;

    [Header("Botín (Loot)")]
    [SerializeField, Range(0f, 1f)] private float probabilidadDrop = 0.35f;
    [SerializeField, Range(0f, 1f)] private float probabilidadDropGema = 0.25f;
    [SerializeField] private List<EntradaLoot> tablaLoot = new List<EntradaLoot>();

    private float currentHealth;
    private bool muerto;
    
    // Referencia al script de movimiento
    private EnemyBase guardScript;

    void Start()
    {
        currentHealth = maxHealth;
        guardScript = GetComponent<EnemyBase>();
    }

    public void AplicarMultiplicadorVida(float multVida)
    {
        if (multVida <= 0f) return;
        maxHealth *= multVida;
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (muerto) return;

        currentHealth -= amount;

        // Si recibe daño, se pone en modo persecución automáticamente
        if (guardScript != null)
        {
            guardScript.currentState = EnemyBase.State.SEEK;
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

        SoltarLoot();
        Destroy(gameObject);
    }

    private void SoltarLoot()
    {
        bool soltoCarta = false;
        if (tablaLoot != null && tablaLoot.Count > 0 && Random.value <= probabilidadDrop)
        {
            EntradaLoot elegida = tablaLoot[Random.Range(0, tablaLoot.Count)];
            if (elegida != null)
            {
                soltoCarta = true;
                string nombreObjeto = string.IsNullOrWhiteSpace(elegida.nombreMostrar) ? "LootDrop" : $"Loot_{elegida.nombreMostrar}";
                GameObject dropGO = new GameObject(nombreObjeto);
                dropGO.transform.position = new Vector3(transform.position.x, 0f, transform.position.z);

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
                    elegida.descripcion
                );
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
}
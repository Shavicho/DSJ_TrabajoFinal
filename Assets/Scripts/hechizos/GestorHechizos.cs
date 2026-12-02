using UnityEngine;

public class GestorHechizos : MonoBehaviour
{
    [SerializeField] private PlayerStats playerStats;

    [Header("Hojas de habilidades (arrastra tus SelloUnion)")]
    [SerializeField] private SelloUnion[] hojas;

    public SelloUnion[] Hojas => hojas;
    public HechizoBase ObtenerHechizo(AtributosCarta.TipoEfecto efecto) => BuscarHechizo(efecto);

    private HechizoBase[] hechizos;
    private float[] ultimoLanzamiento; // cooldown por hoja
    private Animator animator;
    private ClickToMove clickToMove;

    void Awake()
    {
        hechizos = GetComponents<HechizoBase>();
        animator = GetComponentInChildren<Animator>();
        clickToMove = GetComponent<ClickToMove>();
        ultimoLanzamiento = new float[hojas.Length];
        for (int i = 0; i < ultimoLanzamiento.Length; i++) ultimoLanzamiento[i] = -999f;
    }

    void Update()
    {
        if (GameInputState.IsUIOpen) return;

        for (int i = 0; i < hojas.Length; i++)
        {
            if (hojas[i] == null || !hojas[i].desbloqueada) continue;

            if (Input.GetKeyDown(hojas[i].tecla))
                Lanzar(i);
        }
    }

    void Lanzar(int indiceHoja)
    {
        SelloUnion hoja = hojas[indiceHoja];

        // 1. ¿Qué carta de hechizo hay en esta hoja?
        AtributosCarta carta = hoja.ObtenerHechizoBase();
        if (carta == null)
        {
            Debug.Log("La hoja " + hoja.tecla + " no tiene ninguna carta de hechizo.");
            return;
        }

        // 2. ¿Existe un script de hechizo para ese efecto?
        HechizoBase hechizo = BuscarHechizo(carta.efecto);
        if (hechizo == null)
        {
            Debug.LogWarning("No hay un script de hechizo para el efecto " + carta.efecto);
            return;
        }

        // 3. Modificadores de ESTA hoja (filtrados por tags del hechizo base)
        hoja.CalcularModificadores(
            out float danoExtra,
            out int proyectilesExtra,
            out float vidaExtra,
            out float velocidadAtaqueExtra,
            out float reduccionCooldownExtra);

        // 3b. Bonos del Amuleto Arcano
        AmuletoManager amuleto = AmuletoManager.Instance;
        float reduccionCosteMana = 0f;
        float reduccionCooldownAmuletoPct = 0f;

        if (amuleto != null)
        {
            danoExtra += amuleto.CalcularBonoDanoPorTags(carta.tagsPropios);
            reduccionCosteMana = amuleto.ReduccionCosteMana;
            reduccionCooldownAmuletoPct = amuleto.ReduccionCooldown;
        }

        // 4. Cooldown efectivo de la hoja y maná
        float cooldownEfectivo = hechizo.ObtenerCooldownEfectivo(reduccionCooldownExtra, reduccionCooldownAmuletoPct);
        if (Time.time < ultimoLanzamiento[indiceHoja] + cooldownEfectivo) return;

        float costeManaFinal = hechizo.ManaCost * (1f - reduccionCosteMana / 100f);
        if (!playerStats.TrySpendMana(costeManaFinal)) return;
        ultimoLanzamiento[indiceHoja] = Time.time;

        // 5. Lanzamiento
        hechizo.Lanzar(danoExtra, proyectilesExtra, vidaExtra, velocidadAtaqueExtra);
        if (animator != null) animator.SetTrigger("Atacar");
        if (clickToMove != null) clickToMove.DetenerPorCasteo();
    }

    HechizoBase BuscarHechizo(AtributosCarta.TipoEfecto efecto)
    {
        if (hechizos == null || hechizos.Length == 0)
        {
            hechizos = GetComponents<HechizoBase>();
        }

        foreach (HechizoBase h in hechizos)
        {
            if (h != null && h.Efecto == efecto)
                return h;
        }

        // Respaldo explícito por componente según TipoEfecto
        switch (efecto)
        {
            case AtributosCarta.TipoEfecto.BolaDeFuego:
                return GetComponent<FireballSkill>();
            case AtributosCarta.TipoEfecto.Piroclasto:
                return GetComponent<PiroclastoSkill>();
            case AtributosCarta.TipoEfecto.InvocarZombie:
                return GetComponent<InvocarZombieSkill>();
            default:
                return null;
        }
    }
}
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
    private HechizoBase[] canalizandoEnHoja;
    private Animator animator;
    private ClickToMove clickToMove;

    void Awake()
    {
        hechizos = GetComponents<HechizoBase>();
        animator = GetComponentInChildren<Animator>();
        clickToMove = GetComponent<ClickToMove>();
        ultimoLanzamiento = new float[hojas.Length];
        canalizandoEnHoja = new HechizoBase[hojas.Length];
        for (int i = 0; i < ultimoLanzamiento.Length; i++) ultimoLanzamiento[i] = -999f;
    }

    void Update()
    {
        if (GameInputState.IsUIOpen || (playerStats != null && playerStats.CurrentHealth <= 0f))
        {
            CancelarTodasLasCanalizaciones();
            return;
        }

        for (int i = 0; i < hojas.Length; i++)
        {
            if (hojas[i] == null || !hojas[i].desbloqueada)
            {
                CancelarCanalizacionEnHoja(i);
                continue;
            }

            AtributosCarta carta = hojas[i].ObtenerHechizoBase();
            HechizoBase hechizo = carta != null ? BuscarHechizo(carta.efecto) : null;

            if (canalizandoEnHoja[i] != null && canalizandoEnHoja[i] != hechizo)
            {
                CancelarCanalizacionEnHoja(i);
            }

            if (hechizo != null && hechizo.EsCanalizado)
            {
                if (Input.GetKeyUp(hojas[i].tecla) || !Input.GetKey(hojas[i].tecla))
                {
                    CancelarCanalizacionEnHoja(i);
                }
                else if (Input.GetKey(hojas[i].tecla))
                {
                    Canalizar(i, hojas[i], carta, hechizo);
                }
                continue;
            }

            if (Input.GetKeyDown(hojas[i].tecla))
                Lanzar(i);
        }
    }

    void OnDisable()
    {
        CancelarTodasLasCanalizaciones();
    }

    private void CancelarTodasLasCanalizaciones()
    {
        if (canalizandoEnHoja == null) return;
        for (int i = 0; i < canalizandoEnHoja.Length; i++)
        {
            CancelarCanalizacionEnHoja(i);
        }
    }

    private void CancelarCanalizacionEnHoja(int indiceHoja)
    {
        if (canalizandoEnHoja == null || indiceHoja < 0 || indiceHoja >= canalizandoEnHoja.Length) return;
        if (canalizandoEnHoja[indiceHoja] == null) return;

        canalizandoEnHoja[indiceHoja].CancelarCanalizacion();
        canalizandoEnHoja[indiceHoja] = null;
        ultimoLanzamiento[indiceHoja] = Time.time;
    }

    private void Canalizar(int indiceHoja, SelloUnion hoja, AtributosCarta carta, HechizoBase hechizo)
    {
        hoja.CalcularModificadores(
            out float danoExtra,
            out int proyectilesExtra,
            out float vidaExtra,
            out float velocidadAtaqueExtra,
            out float reduccionCooldownExtra,
            out float areaExtra);

        AmuletoManager amuleto = AmuletoManager.Instance;
        float reduccionCosteMana = 0f;
        float reduccionCooldownAmuletoPct = 0f;

        if (amuleto != null)
        {
            danoExtra += amuleto.CalcularBonoDanoPorTags(carta.tagsPropios);
            areaExtra += amuleto.PorcentajeAreaTotal;
            reduccionCosteMana = amuleto.ReduccionCosteMana;
            reduccionCooldownAmuletoPct = amuleto.ReduccionCooldown;
        }

        if (canalizandoEnHoja[indiceHoja] == null)
        {
            float cooldownEfectivo = hechizo.ObtenerCooldownEfectivo(reduccionCooldownExtra, reduccionCooldownAmuletoPct);
            if (Time.time < ultimoLanzamiento[indiceHoja] + cooldownEfectivo) return;
        }

        float costeManaPorSegundo = hechizo.ObtenerCosteManaCanalizacionPorSegundo() * (1f - reduccionCosteMana / 100f);
        float manaEsteFrame = Mathf.Max(0f, costeManaPorSegundo) * Time.deltaTime;
        if (playerStats != null)
        {
            bool tieneMana = canalizandoEnHoja[indiceHoja] == null
                ? playerStats.TrySpendMana(Mathf.Max(0.01f, manaEsteFrame))
                : playerStats.TrySpendMana(manaEsteFrame);

            if (!tieneMana)
            {
                CancelarCanalizacionEnHoja(indiceHoja);
                return;
            }
        }

        if (canalizandoEnHoja[indiceHoja] == null)
        {
            canalizandoEnHoja[indiceHoja] = hechizo;
            ultimoLanzamiento[indiceHoja] = Time.time;
            if (animator != null) animator.SetTrigger("Atacar");
        }

        hechizo.Lanzar(danoExtra, proyectilesExtra, vidaExtra, velocidadAtaqueExtra, areaExtra);
        if (clickToMove != null) clickToMove.DetenerPorCasteo();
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
            out float reduccionCooldownExtra,
            out float areaExtra);

        // 3b. Bonos del Amuleto Arcano
        AmuletoManager amuleto = AmuletoManager.Instance;
        float reduccionCosteMana = 0f;
        float reduccionCooldownAmuletoPct = 0f;

        if (amuleto != null)
        {
            danoExtra += amuleto.CalcularBonoDanoPorTags(carta.tagsPropios);
            areaExtra += amuleto.PorcentajeAreaTotal;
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
        hechizo.Lanzar(danoExtra, proyectilesExtra, vidaExtra, velocidadAtaqueExtra, areaExtra);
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
            case AtributosCarta.TipoEfecto.TormentaHielo:
                return GetComponent<HieloCanalizadoSkill>();
            default:
                return null;
        }
    }
}
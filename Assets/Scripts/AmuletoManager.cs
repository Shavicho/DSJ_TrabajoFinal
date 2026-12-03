using System;
using System.Collections.Generic;
using UnityEngine;

public class AmuletoManager : MonoBehaviour
{
    public static AmuletoManager Instance { get; private set; }

    [Header("Engarces del Amuleto (6 slots)")]
    [SerializeField] private SlotGema[] engarcesAmuleto = new SlotGema[6];

    public event Action OnAmuletoActualizado;

    // Rubí
    public float VidaPlana { get; private set; }
    public float PorcentajeVida { get; private set; }
    public float RegeneracionVida { get; private set; }
    public float ArmaduraPlana { get; private set; }
    public float PorcentajeArmadura { get; private set; }

    // Zafiro
    public float ManaPlano { get; private set; }
    public float PorcentajeMana { get; private set; }
    public float RegeneracionMana { get; private set; }
    public float ReduccionCosteMana { get; private set; }

    // Esmeralda
    public float ProbabilidadCritico { get; private set; }
    public float MultiplicadorCritico { get; private set; }
    public float VelocidadMovimiento { get; private set; }
    public float ReduccionCooldown { get; private set; }

    // Topacio
    public float DanoFuego { get; private set; }
    public float DanoHielo { get; private set; }
    public float DanoNaturaleza { get; private set; }
    public float DanoInvocaciones { get; private set; }
    public float DanoGlobal { get; private set; }

    // Amatista
    public float PorcentajeAreaTotal { get; private set; }
    public float PorcentajeVidaInvocacionesTotal { get; private set; }
    public float VelocidadAtaqueInvocacionesTotal { get; private set; }
    public float RoboVidaHechizosTotal { get; private set; }

    public float ArmaduraTotal => ArmaduraPlana * (1f + PorcentajeArmadura / 100f);

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    void Start()
    {
        RecalcularStats();
    }

    public void RegistrarEngarces(SlotGema[] slots)
    {
        engarcesAmuleto = slots ?? Array.Empty<SlotGema>();
        RecalcularStats();
    }

    public void RecalcularStats()
    {
        VidaPlana = 0f;
        PorcentajeVida = 0f;
        RegeneracionVida = 0f;
        ArmaduraPlana = 0f;
        PorcentajeArmadura = 0f;

        ManaPlano = 0f;
        PorcentajeMana = 0f;
        RegeneracionMana = 0f;
        ReduccionCosteMana = 0f;

        ProbabilidadCritico = 0f;
        MultiplicadorCritico = 0f;
        VelocidadMovimiento = 0f;
        ReduccionCooldown = 0f;

        DanoFuego = 0f;
        DanoHielo = 0f;
        DanoNaturaleza = 0f;
        DanoInvocaciones = 0f;
        DanoGlobal = 0f;

        PorcentajeAreaTotal = 0f;
        PorcentajeVidaInvocacionesTotal = 0f;
        VelocidadAtaqueInvocacionesTotal = 0f;
        RoboVidaHechizosTotal = 0f;

        if (engarcesAmuleto != null)
        {
            for (int i = 0; i < engarcesAmuleto.Length; i++)
            {
                SlotGema slot = engarcesAmuleto[i];
                if (slot == null) continue;

                GemaItem gema = slot.ObtenerGemaEquipada();
                if (gema == null || gema.Datos == null || gema.Datos.afijos == null) continue;

                List<AfijoGema> afijos = gema.Datos.afijos;
                for (int j = 0; j < afijos.Count; j++)
                {
                    AfijoGema afijo = afijos[j];
                    if (afijo == null) continue;
                    SumarAfijo(afijo.tipo, afijo.valor);
                }
            }
        }

        ReduccionCosteMana = Mathf.Clamp(ReduccionCosteMana, 0f, 75f);
        ReduccionCooldown = Mathf.Clamp(ReduccionCooldown, 0f, 75f);
        ProbabilidadCritico = Mathf.Clamp(ProbabilidadCritico, 0f, 100f);

        OnAmuletoActualizado?.Invoke();
    }

    private void SumarAfijo(TipoAfijoGema tipo, float valor)
    {
        switch (tipo)
        {
            case TipoAfijoGema.VidaPlana: VidaPlana += valor; break;
            case TipoAfijoGema.PorcentajeVida: PorcentajeVida += valor; break;
            case TipoAfijoGema.RegeneracionVida: RegeneracionVida += valor; break;
            case TipoAfijoGema.ArmaduraPlana: ArmaduraPlana += valor; break;
            case TipoAfijoGema.PorcentajeArmadura: PorcentajeArmadura += valor; break;

            case TipoAfijoGema.ManaPlano: ManaPlano += valor; break;
            case TipoAfijoGema.PorcentajeMana: PorcentajeMana += valor; break;
            case TipoAfijoGema.RegeneracionMana: RegeneracionMana += valor; break;
            case TipoAfijoGema.ReduccionCosteMana: ReduccionCosteMana += valor; break;

            case TipoAfijoGema.ProbabilidadCritico: ProbabilidadCritico += valor; break;
            case TipoAfijoGema.MultiplicadorCritico: MultiplicadorCritico += valor; break;
            case TipoAfijoGema.VelocidadMovimiento: VelocidadMovimiento += valor; break;
            case TipoAfijoGema.ReduccionCooldown: ReduccionCooldown += valor; break;

            case TipoAfijoGema.DanoFuego: DanoFuego += valor; break;
            case TipoAfijoGema.DanoHielo: DanoHielo += valor; break;
            case TipoAfijoGema.DanoNaturaleza: DanoNaturaleza += valor; break;
            case TipoAfijoGema.DanoInvocaciones: DanoInvocaciones += valor; break;
            case TipoAfijoGema.DanoGlobal: DanoGlobal += valor; break;

            case TipoAfijoGema.PorcentajeArea: PorcentajeAreaTotal += valor; break;
            case TipoAfijoGema.PorcentajeVidaInvocaciones: PorcentajeVidaInvocacionesTotal += valor; break;
            case TipoAfijoGema.VelocidadAtaqueInvocaciones: VelocidadAtaqueInvocacionesTotal += valor; break;
            case TipoAfijoGema.RoboVidaHechizos: RoboVidaHechizosTotal += valor; break;
        }
    }

    public float CalcularBonoDanoPorTags(List<AtributosCarta.TagCarta> tagsPropios)
    {
        float bono = DanoGlobal;

        if (tagsPropios != null)
        {
            if (tagsPropios.Contains(AtributosCarta.TagCarta.Fuego)) bono += DanoFuego;
            if (tagsPropios.Contains(AtributosCarta.TagCarta.Hielo)) bono += DanoHielo;
            if (tagsPropios.Contains(AtributosCarta.TagCarta.Naturaleza)) bono += DanoNaturaleza;
            if (tagsPropios.Contains(AtributosCarta.TagCarta.Invocacion)) bono += DanoInvocaciones;
        }

        return bono;
    }

    public float CalcularMultiplicadorCritico(out bool esCritico)
    {
        esCritico = ProbabilidadCritico > 0f && UnityEngine.Random.Range(0f, 100f) < ProbabilidadCritico;
        if (!esCritico) return 1f;
        return 2.0f + (MultiplicadorCritico / 100f);
    }
}

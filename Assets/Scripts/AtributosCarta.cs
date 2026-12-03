using System.Collections.Generic;
using System.Globalization;
using System.Text;
using TMPro;
using UnityEngine;

public class AtributosCarta : MonoBehaviour
{
    public enum TipoDeCarta { HechizoBase, Modificador }
    public enum TipoEfecto { BolaDeFuego, Rayo, Multiproyectil, DanoAumentado, Piroclasto, InvocarZombie, TormentaHielo }
    public enum TagCarta { General, Fuego, Proyectil, Invocacion, Area, Hielo, Naturaleza }

    [Header("Identidad y Progresión")]
    public string idCarta;
    [Min(1)] public int nivelCarta = 1;

    [Header("Configuración de la Carta")]
    public string nombreCarta;
    [TextArea] public string descripcion;
    public TipoDeCarta tipo;
    public TipoEfecto efecto;

    [Header("Tags de Compatibilidad")]
    public List<TagCarta> tagsPropios = new List<TagCarta>();
    public List<TagCarta> tagsRequeridos = new List<TagCarta>();

    [Header("Valores del Modificador (%)")]
    public float porcentajeDanoExtra = 0f;
    public int proyectilesExtra = 0;
    public float porcentajeVidaExtra = 0f;
    public float velocidadAtaqueExtra = 0f;
    public float reduccionCooldownExtra = 0f;
    public float porcentajeAreaExtra = 0f;

    private TextMeshProUGUI etiquetaNivel;

    void Awake()
    {
        nivelCarta = Mathf.Max(1, nivelCarta);
        AsegurarIdCarta();
        ActualizarEtiquetaNivel();
    }

    public void AsegurarIdCarta()
    {
        if (!string.IsNullOrWhiteSpace(idCarta))
        {
            idCarta = idCarta.Trim();
            return;
        }

        string fuente = !string.IsNullOrWhiteSpace(nombreCarta) ? nombreCarta : efecto.ToString();
        idCarta = NormalizarId(fuente);
    }

    public void SubirNivel(int niveles = 1)
    {
        if (niveles <= 0) return;
        nivelCarta = Mathf.Max(1, nivelCarta) + niveles;
        ActualizarEtiquetaNivel();
    }

    public float ObtenerPorcentajeDanoEfectivo()
    {
        int nivelesExtra = Mathf.Max(0, nivelCarta - 1);
        if (tipo == TipoDeCarta.HechizoBase)
        {
            return nivelesExtra * 10f;
        }

        return porcentajeDanoExtra + nivelesExtra * 1f;
    }

    public float ObtenerPorcentajeVidaEfectivo()
    {
        int nivelesExtra = Mathf.Max(0, nivelCarta - 1);
        if (tipo == TipoDeCarta.HechizoBase)
        {
            return efecto == TipoEfecto.InvocarZombie ? nivelesExtra * 10f : 0f;
        }

        return porcentajeVidaExtra > 0f ? porcentajeVidaExtra + nivelesExtra * 1f : 0f;
    }

    public float ObtenerPorcentajeAreaEfectivo()
    {
        int nivelesExtra = Mathf.Max(0, nivelCarta - 1);
        if (tipo == TipoDeCarta.HechizoBase || Mathf.Approximately(porcentajeAreaExtra, 0f))
        {
            return 0f;
        }

        float signo = Mathf.Sign(porcentajeAreaExtra);
        return porcentajeAreaExtra + signo * nivelesExtra * 1f;
    }

    public void ActualizarEtiquetaNivel()
    {
        if (etiquetaNivel == null)
        {
            Transform existente = transform.Find("EtiquetaNivel");
            if (existente != null)
            {
                etiquetaNivel = existente.GetComponent<TextMeshProUGUI>();
            }
        }

        if (etiquetaNivel == null)
        {
            etiquetaNivel = CrearEtiquetaNivel();
        }

        if (etiquetaNivel != null)
        {
            etiquetaNivel.text = $"Nv.{Mathf.Max(1, nivelCarta)}";
        }
    }

    private TextMeshProUGUI CrearEtiquetaNivel()
    {
        GameObject badgeGO = new GameObject("EtiquetaNivel", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        badgeGO.layer = gameObject.layer;
        badgeGO.transform.SetParent(transform, false);

        RectTransform rt = badgeGO.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(1f, 0f);
        rt.anchorMax = new Vector2(1f, 0f);
        rt.pivot = new Vector2(1f, 0f);
        rt.anchoredPosition = new Vector2(-2f, 2f);
        rt.sizeDelta = new Vector2(44f, 18f);

        TextMeshProUGUI tmp = badgeGO.GetComponent<TextMeshProUGUI>();
        tmp.fontSize = 11f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.BottomRight;
        tmp.color = new Color(1f, 0.9f, 0.45f, 1f);
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.NoWrap;
        tmp.outlineWidth = 0.25f;
        tmp.outlineColor = new Color32(0, 0, 0, 220);

        return tmp;
    }

    private static string NormalizarId(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return "carta";

        string normalized = texto.Trim().Normalize(NormalizationForm.FormD);
        StringBuilder sb = new StringBuilder();
        bool ultimoFueGuionBajo = false;

        foreach (char c in normalized)
        {
            UnicodeCategory cat = CharUnicodeInfo.GetUnicodeCategory(c);
            if (cat == UnicodeCategory.NonSpacingMark) continue;

            if (char.IsLetterOrDigit(c))
            {
                sb.Append(char.ToLowerInvariant(c));
                ultimoFueGuionBajo = false;
            }
            else if (!ultimoFueGuionBajo && sb.Length > 0)
            {
                sb.Append('_');
                ultimoFueGuionBajo = true;
            }
        }

        string resultado = sb.ToString().Trim('_');
        return string.IsNullOrEmpty(resultado) ? "carta" : resultado;
    }
}
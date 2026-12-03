using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class LootDrop : MonoBehaviour
{
    [Header("Identidad y Visual")]
    public string idCarta;
    public string nombreMostrar = "";
    public AtributosCarta.TipoDeCarta tipoCarta = AtributosCarta.TipoDeCarta.Modificador;
    public AtributosCarta.TipoEfecto efecto = AtributosCarta.TipoEfecto.DanoAumentado;
    public Color colorRareza = new Color(1f, 0.65f, 0.15f, 1f);
    [TextArea] public string descripcion;

    [Header("Estadísticas Base")]
    public float porcentajeDanoBase;
    public float porcentajeVidaBase;
    public int proyectilesExtra;
    public float velocidadAtaqueExtra;
    public float reduccionCooldownExtra;
    public float porcentajeAreaBase;

    [Header("Tags de Compatibilidad")]
    public List<AtributosCarta.TagCarta> tagsPropios = new List<AtributosCarta.TagCarta>();
    public List<AtributosCarta.TagCarta> tagsRequeridos = new List<AtributosCarta.TagCarta>();

    [Header("Sprites de Carta")]
    public Sprite imagenRectangular;
    public Sprite imagenCircular;

    [Header("Datos de Gema (opcional)")]
    public bool esGema;
    public DatosGema datosGema;

    private bool recogido;
    private bool visualesCreados;
    private Transform nucleoVisual;
    private Material matNucleo;
    private Material matRayo;
    private float faseRotacion;

    void Awake()
    {
        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;
        col.radius = 1.15f;

        faseRotacion = Random.Range(0f, Mathf.PI * 2f);
        ConstruirVisualSiFalta();
    }

    void OnEnable()
    {
        LootLabelsUI ui = LootLabelsUI.ObtenerOInstanciar();
        if (ui != null)
        {
            ui.Registrar(this);
        }
    }

    void OnDisable()
    {
        if (LootLabelsUI.Instance != null)
        {
            LootLabelsUI.Instance.Desregistrar(this);
        }
    }

    void Update()
    {
        if (nucleoVisual != null)
        {
            nucleoVisual.Rotate(Vector3.up, 75f * Time.deltaTime, Space.World);
            float flotacion = Mathf.Sin(Time.time * 2.6f + faseRotacion) * 0.08f;
            nucleoVisual.localPosition = new Vector3(0f, 0.35f + flotacion, 0f);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (recogido) return;
        if (!other.CompareTag("Player")) return;

        Recoger();
    }

    public void Configurar(
        string id,
        string nombre,
        AtributosCarta.TipoDeCarta tipo,
        AtributosCarta.TipoEfecto tipoEfecto,
        Color rareza,
        float danoBase,
        float vidaBase,
        int projExtra,
        float velAtaqueExtra,
        float redCooldownExtra,
        List<AtributosCarta.TagCarta> propios,
        List<AtributosCarta.TagCarta> requeridos,
        Sprite rectSprite,
        Sprite circSprite,
        string desc,
        float areaBase = 0f)
    {
        idCarta = id;
        nombreMostrar = nombre;
        tipoCarta = tipo;
        efecto = tipoEfecto;
        colorRareza = rareza;
        porcentajeDanoBase = danoBase;
        porcentajeVidaBase = vidaBase;
        proyectilesExtra = projExtra;
        velocidadAtaqueExtra = velAtaqueExtra;
        reduccionCooldownExtra = redCooldownExtra;
        porcentajeAreaBase = areaBase;
        tagsPropios = propios != null ? new List<AtributosCarta.TagCarta>(propios) : new List<AtributosCarta.TagCarta>();
        tagsRequeridos = requeridos != null ? new List<AtributosCarta.TagCarta>(requeridos) : new List<AtributosCarta.TagCarta>();
        imagenRectangular = rectSprite;
        imagenCircular = circSprite;
        descripcion = desc;

        AplicarColorVisual();
        LootLabelsUI.Instance?.ActualizarPlaca(this);
    }

    public void ConfigurarGema(DatosGema datos)
    {
        if (datos == null) return;
        esGema = true;
        datosGema = datos;
        idCarta = string.Empty;
        nombreMostrar = FormatearNombrePlacaGema(datos);
        colorRareza = datos.ObtenerColorGrado();
        AplicarColorVisual();
        LootLabelsUI.Instance?.ActualizarPlaca(this);
    }

    public string ObtenerTextoPlaca()
    {
        if (esGema && datosGema != null)
        {
            return FormatearNombrePlacaGema(datosGema);
        }

        if (!string.IsNullOrWhiteSpace(nombreMostrar))
        {
            return nombreMostrar;
        }

        return string.IsNullOrWhiteSpace(idCarta) ? string.Empty : idCarta;
    }

    public Color ObtenerColorPlaca()
    {
        if (esGema && datosGema != null)
        {
            return datosGema.ObtenerColorGrado();
        }
        return colorRareza;
    }

    public static string FormatearNombrePlacaGema(DatosGema datos)
    {
        if (datos == null) return "[Gema]";
        string nombreColor;
        switch (datos.color)
        {
            case ColorGema.Rubi: nombreColor = "Rubí"; break;
            case ColorGema.Zafiro: nombreColor = "Zafiro"; break;
            case ColorGema.Esmeralda: nombreColor = "Esmeralda"; break;
            case ColorGema.Topacio: nombreColor = "Topacio"; break;
            default: nombreColor = datos.color.ToString(); break;
        }
        return $"[Gema Grado {datos.ObtenerRomanoGrado()}] {nombreColor}";
    }

    public void Recoger()
    {
        if (recogido) return;
        recogido = true;

        if (esGema && datosGema != null)
        {
            InventarioGemasManager invGemas = InventarioGemasManager.Instance != null
                ? InventarioGemasManager.Instance
                : FindAnyObjectByType<InventarioGemasManager>(FindObjectsInactive.Include);

            if (invGemas != null)
            {
                invGemas.AgregarGema(datosGema);
            }
            else
            {
                Debug.LogWarning("[LootDrop] No se encontró InventarioGemasManager en la escena.");
            }

            if (LootLabelsUI.Instance != null)
            {
                LootLabelsUI.Instance.Desregistrar(this);
            }

            Destroy(gameObject);
            return;
        }

        InventarioCartasManager inventario = FindAnyObjectByType<InventarioCartasManager>(FindObjectsInactive.Include);
        if (inventario != null)
        {
            GameObject tempGO = new GameObject("TempLootCardData");
            AtributosCarta attrs = tempGO.AddComponent<AtributosCarta>();
            attrs.idCarta = idCarta;
            attrs.nivelCarta = 1;
            attrs.nombreCarta = nombreMostrar;
            attrs.descripcion = descripcion;
            attrs.tipo = tipoCarta;
            attrs.efecto = efecto;
            attrs.porcentajeDanoExtra = porcentajeDanoBase;
            attrs.porcentajeVidaExtra = porcentajeVidaBase;
            attrs.proyectilesExtra = proyectilesExtra;
            attrs.velocidadAtaqueExtra = velocidadAtaqueExtra;
            attrs.reduccionCooldownExtra = reduccionCooldownExtra;
            attrs.porcentajeAreaExtra = porcentajeAreaBase;
            attrs.tagsPropios = tagsPropios != null
                ? new List<AtributosCarta.TagCarta>(tagsPropios)
                : new List<AtributosCarta.TagCarta>();
            attrs.tagsRequeridos = tagsRequeridos != null
                ? new List<AtributosCarta.TagCarta>(tagsRequeridos)
                : new List<AtributosCarta.TagCarta>();

            CartaArrastrable arrastrable = tempGO.AddComponent<CartaArrastrable>();
            arrastrable.imagenRectangular = imagenRectangular;
            arrastrable.imagenCircular = imagenCircular;

            inventario.AgregarCarta(attrs);
            Destroy(tempGO);
        }
        else
        {
            Debug.LogWarning("[LootDrop] No se encontró InventarioCartasManager en la escena.");
        }

        if (LootLabelsUI.Instance != null)
        {
            LootLabelsUI.Instance.Desregistrar(this);
        }

        Destroy(gameObject);
    }

    private void ConstruirVisualSiFalta()
    {
        if (visualesCreados) return;
        visualesCreados = true;

        // Núcleo ligero (diamante rotado usando cubo pequeño escalado)
        GameObject gema = GameObject.CreatePrimitive(PrimitiveType.Cube);
        gema.name = "NucleoLoot";
        Destroy(gema.GetComponent<Collider>());
        gema.transform.SetParent(transform, false);
        gema.transform.localPosition = new Vector3(0f, 0.35f, 0f);
        gema.transform.localRotation = Quaternion.Euler(45f, 0f, 45f);
        gema.transform.localScale = new Vector3(0.28f, 0.28f, 0.28f);
        nucleoVisual = gema.transform;

        Shader litShader = Shader.Find("Universal Render Pipeline/Lit");
        if (litShader == null) litShader = Shader.Find("Standard");

        Renderer rendGema = gema.GetComponent<Renderer>();
        if (litShader != null && rendGema != null)
        {
            matNucleo = new Material(litShader);
            rendGema.sharedMaterial = matNucleo;
        }

        // Rayo vertical semitransparente
        GameObject rayo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        rayo.name = "RayoLoot";
        Destroy(rayo.GetComponent<Collider>());
        rayo.transform.SetParent(transform, false);
        rayo.transform.localPosition = new Vector3(0f, 1.15f, 0f);
        rayo.transform.localScale = new Vector3(0.08f, 1.1f, 0.08f);

        Shader unlitShader = Shader.Find("Universal Render Pipeline/Unlit");
        if (unlitShader == null) unlitShader = Shader.Find("Unlit/Color");

        Renderer rendRayo = rayo.GetComponent<Renderer>();
        if (unlitShader != null && rendRayo != null)
        {
            matRayo = new Material(unlitShader);
            ConfigurarMaterialTransparente(matRayo);
            rendRayo.sharedMaterial = matRayo;
        }

        AplicarColorVisual();
    }

    private void AplicarColorVisual()
    {
        if (matNucleo != null)
        {
            Color baseCol = colorRareza;
            baseCol.a = 1f;
            if (matNucleo.HasProperty("_BaseColor")) matNucleo.SetColor("_BaseColor", baseCol);
            if (matNucleo.HasProperty("_Color")) matNucleo.SetColor("_Color", baseCol);

            matNucleo.EnableKeyword("_EMISSION");
            if (matNucleo.HasProperty("_EmissionColor"))
            {
                matNucleo.SetColor("_EmissionColor", baseCol * 2.2f);
            }
        }

        if (matRayo != null)
        {
            Color rayCol = colorRareza;
            rayCol.a = 0.26f;
            if (matRayo.HasProperty("_BaseColor")) matRayo.SetColor("_BaseColor", rayCol);
            if (matRayo.HasProperty("_Color")) matRayo.SetColor("_Color", rayCol);
        }
    }

    private static void ConfigurarMaterialTransparente(Material mat)
    {
        if (mat.HasProperty("_Surface")) mat.SetFloat("_Surface", 1f);
        if (mat.HasProperty("_Blend")) mat.SetFloat("_Blend", 0f);
        if (mat.HasProperty("_SrcBlend")) mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        if (mat.HasProperty("_DstBlend")) mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        if (mat.HasProperty("_ZWrite")) mat.SetInt("_ZWrite", 0);
        mat.DisableKeyword("_ALPHATEST_ON");
        mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        mat.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
    }

    void OnDestroy()
    {
        if (matNucleo != null) Destroy(matNucleo);
        if (matRayo != null) Destroy(matRayo);
    }
}

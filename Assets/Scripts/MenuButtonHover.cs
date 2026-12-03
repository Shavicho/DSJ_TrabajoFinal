using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class MenuButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Referencias")]
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI label;

    [Header("Colores")]
    [SerializeField] private Color normalColor = new Color(0.86f, 0.88f, 0.91f, 1f);
    [SerializeField] private Color hoverColor = new Color(0.431f, 0.886f, 1f, 1f);      // #6EE2FF
    [SerializeField] private Color disabledColor = new Color(0.333f, 0.357f, 0.4f, 1f); // #555B66

    [Header("Animación")]
    [SerializeField] private float hoverOffsetX = 12f;
    [SerializeField] private float transitionSpeed = 14f;

    private RectTransform labelRect;
    private Vector2 baseLabelPos;
    private Image indicatorImage;
    private bool isHovered;
    private float hoverBlend;
    private bool initialized;

    private void Awake()
    {
        Inicializar();
    }

    private void OnEnable()
    {
        Inicializar();
        isHovered = false;
        hoverBlend = 0f;
        AplicarEstadoVisual(0f);
    }

    private void OnDisable()
    {
        isHovered = false;
        hoverBlend = 0f;
        if (initialized)
            AplicarEstadoVisual(0f);
    }

    private void Update()
    {
        if (!initialized) return;

        bool interactuable = button != null && button.interactable;
        float target = (interactuable && isHovered) ? 1f : 0f;

        if (!Mathf.Approximately(hoverBlend, target))
        {
            hoverBlend = Mathf.MoveTowards(hoverBlend, target, Time.unscaledDeltaTime * transitionSpeed);
            AplicarEstadoVisual(hoverBlend);
        }
        else if (!interactuable && label != null && label.color != disabledColor)
        {
            AplicarEstadoVisual(0f);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button != null && !button.interactable) return;
        isHovered = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
    }

    public void RefrescarEstado()
    {
        Inicializar();
        if (button != null && !button.interactable)
        {
            isHovered = false;
            hoverBlend = 0f;
        }
        AplicarEstadoVisual(hoverBlend);
    }

    private void Inicializar()
    {
        if (initialized) return;

        if (button == null)
            button = GetComponent<Button>();

        if (label == null)
            label = GetComponentInChildren<TextMeshProUGUI>(true);

        if (label != null)
        {
            labelRect = label.rectTransform;
            baseLabelPos = labelRect.anchoredPosition;
        }

        CrearIndicadorLateral();
        initialized = true;
    }

    private void CrearIndicadorLateral()
    {
        Transform existente = transform.Find("HoverIndicator");
        if (existente != null)
        {
            indicatorImage = existente.GetComponent<Image>();
            return;
        }

        GameObject go = new GameObject("HoverIndicator", typeof(RectTransform), typeof(Image));
        go.transform.SetParent(transform, false);

        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0f, 0.22f);
        rt.anchorMax = new Vector2(0f, 0.78f);
        rt.pivot = new Vector2(0f, 0.5f);
        rt.anchoredPosition = new Vector2(0f, 0f);
        rt.sizeDelta = new Vector2(3f, 0f);

        indicatorImage = go.GetComponent<Image>();
        indicatorImage.color = new Color(hoverColor.r, hoverColor.g, hoverColor.b, 0f);
        indicatorImage.raycastTarget = false;
    }

    private void AplicarEstadoVisual(float t)
    {
        bool interactuable = button == null || button.interactable;

        if (label != null)
        {
            label.color = interactuable
                ? Color.Lerp(normalColor, hoverColor, t)
                : disabledColor;

            if (labelRect != null)
                labelRect.anchoredPosition = baseLabelPos + new Vector2(hoverOffsetX * t, 0f);
        }

        if (indicatorImage != null)
        {
            float alpha = interactuable ? t * 0.9f : 0f;
            indicatorImage.color = new Color(hoverColor.r, hoverColor.g, hoverColor.b, alpha);
        }
    }
}

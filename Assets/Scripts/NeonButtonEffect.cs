using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class NeonButtonEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Color normalBgColor = new Color(0.04f, 0.14f, 0.18f, 0.9f);
    public Color hoverBgColor = new Color(0.0f, 0.85f, 0.95f, 1f);
    public Color normalTextColor = new Color(0.0f, 0.95f, 1f, 1f);
    public Color hoverTextColor = new Color(0.02f, 0.06f, 0.08f, 1f);
    public float hoverScale = 1.07f;

    private Image bgImage;
    private TextMeshProUGUI labelText;
    private Vector3 targetScale = Vector3.one;

    void Awake()
    {
        bgImage = GetComponent<Image>();
        labelText = GetComponentInChildren<TextMeshProUGUI>();
        ApplyColors(normalBgColor, normalTextColor);
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * 14f);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = Vector3.one * hoverScale;
        ApplyColors(hoverBgColor, hoverTextColor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = Vector3.one;
        ApplyColors(normalBgColor, normalTextColor);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        targetScale = Vector3.one;
        ApplyColors(normalBgColor, normalTextColor);
        if (SoundEffectsManager.Instance != null)
            SoundEffectsManager.Instance.PlayButtonClick();
    }

    private void ApplyColors(Color bg, Color txt)
    {
        if (bgImage != null) bgImage.color = bg;
        if (labelText != null) labelText.color = txt;
    }
}
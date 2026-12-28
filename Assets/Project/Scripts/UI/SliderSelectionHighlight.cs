using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class SliderSelectionHighlight : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private Color selectedColor;

    private Color normalColor;

    private void Awake()
    {
        if (label != null)
            normalColor = label.color;
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (label != null)
            label.color = selectedColor;
    }

    public void OnDeselect(BaseEventData eventData)
    {
        ResetColor();
    }

    private void OnDisable()
    {
        ResetColor();
    }

    private void ResetColor()
    {
        if(label != null)
            label.color = normalColor;
    }
}

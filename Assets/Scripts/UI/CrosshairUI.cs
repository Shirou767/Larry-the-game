using UnityEngine;
using TMPro;

public class CrosshairUI : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI crosshairText;

    [Header("Normal")]
    public string normalCrosshair = "+";
    public float normalSize = 45f;

    [Header("Interactable")]
    public string interactableCrosshair = "⦿";
    public float interactableSize = 42f;

    private void Start()
    {
        SetNormal();
    }

    public void SetNormal()
    {
        if (crosshairText == null) return;

        crosshairText.text = normalCrosshair;
        crosshairText.fontSize = normalSize;
    }

    public void SetInteractable()
    {
        if (crosshairText == null) return;

        crosshairText.text = interactableCrosshair;
        crosshairText.fontSize = interactableSize;
    }
}
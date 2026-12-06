using UnityEngine;

public class TorchColorChanger : MonoBehaviour
{
    private Light torchLight;
    private Color originalColor;

    private void Awake()
    {
        torchLight = GetComponentInChildren<Light>();
        originalColor = torchLight.color;
    }

    public void SetColor(Color color) => torchLight.color = color;

    public void ResetColor() => torchLight.color = originalColor;
}

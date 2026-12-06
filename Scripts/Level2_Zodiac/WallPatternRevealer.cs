using UnityEngine;

public class WallPatternRevealer : MonoBehaviour
{
    [SerializeField] private TimedLightButton button;
    [SerializeField] private GameObject[] patterns;

    private void OnEnable() => button.OnLightChanged += SetRevealed;

    private void OnDisable() => button.OnLightChanged -= SetRevealed;

    private void Start() => SetRevealed(button.IsOn);

    private void SetRevealed(bool revealed)
    {
        foreach (var p in patterns) p.SetActive(revealed);
    }
}

using System;
using System.Collections;
using UnityEngine;

public class TimedLightButton : MonoBehaviour, IInteractable
{
    [SerializeField] private float duration = 10f;
    [SerializeField] private TorchColorChanger[] torches;
    [SerializeField] private Color revealColor = new Color(0.55f, 0.3f, 1f);

    public bool IsOn { get; private set; }
    public event Action<bool> OnLightChanged;

    private Coroutine routine;

    public void OnClicked()
    {
        AudioManager.Instance.PlayLampSwitch();

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(LightRoutine());
    }

    private IEnumerator LightRoutine()
    {
        SetState(true);
        yield return new WaitForSeconds(duration);
        SetState(false);
        routine = null;
    }

    private void SetState(bool on)
    {
        IsOn = on;

        foreach (var t in torches)
        {
            if (on) t.SetColor(revealColor);
            else t.ResetColor();
        }

        OnLightChanged?.Invoke(on);
    }
}

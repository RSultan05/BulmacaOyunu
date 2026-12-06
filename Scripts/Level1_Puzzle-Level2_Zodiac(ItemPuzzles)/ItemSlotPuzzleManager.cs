using System.Collections;
using UnityEngine;

public class ItemSlotPuzzleManager : MonoBehaviour
{
    [SerializeField] private ItemSlot[] slots;
    [SerializeField] private Door door;
    [SerializeField] private float wrongResetDelay = 1.2f;
    [SerializeField] private AudioClip correctSfx;
    [SerializeField] private AudioClip wrongSfx;

    private int requiredCount;
    private bool busy;
    private bool solved;

    private void Awake()
    {
        foreach (var s in slots)
            if (s.Kind == SlotKind.Correct) requiredCount++;
    }

    private void OnEnable()
    {
        foreach (var s in slots) s.Changed += OnSlotChanged;
    }

    private void OnDisable()
    {
        foreach (var s in slots) s.Changed -= OnSlotChanged;
    }

    private void OnSlotChanged(ItemSlot slot)
    {
        if (busy || solved) return;
        if (CountPlaced() < requiredCount) return;

        if (AllCorrect()) StartCoroutine(Solve());
        else StartCoroutine(Fail());
    }

    private int CountPlaced()
    {
        int count = 0;
        foreach (var s in slots)
            if (s.Placed != null) count++;
        return count;
    }

    private bool AllCorrect()
    {
        foreach (var s in slots)
            if (s.Placed != null && !s.IsCorrect) return false;
        return true;
    }

    private IEnumerator Solve()
    {
        solved = true;
        foreach (var s in slots) s.Locked = true;
        AudioManager.Instance.Play(correctSfx);
        yield return new WaitForSeconds(0.5f);
        door.Unlock();
    }

    private IEnumerator Fail()
    {
        busy = true;
        foreach (var s in slots) s.Locked = true;
        AudioManager.Instance.Play(wrongSfx);
        yield return new WaitForSeconds(wrongResetDelay);

        foreach (var s in slots) s.TakeBack(false);
        foreach (var s in slots) s.Locked = false;
        busy = false;
    }
}

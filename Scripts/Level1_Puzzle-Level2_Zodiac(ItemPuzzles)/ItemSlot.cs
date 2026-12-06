using System;
using UnityEngine;

public enum SlotKind { Correct, Wrong }

public class ItemSlot : MonoBehaviour, IInteractable, IItemReceiver
{
    [SerializeField] private SlotKind kind = SlotKind.Wrong;
    [SerializeField] private string requiredItemId;
    [SerializeField] private Transform anchor;
    [SerializeField] private AudioClip placeSfx;

    public PickupItem Placed { get; private set; }
    public bool Locked { get; set; }
    public SlotKind Kind => kind;
    public event Action<ItemSlot> Changed;

    public bool IsCorrect =>
        Placed != null && kind == SlotKind.Correct && Placed.ItemId == requiredItemId;

    private void Awake()
    {
        if (anchor == null) anchor = transform;
    }

    public void OnClicked()
    {
        if (Locked) return;

        if (Placed != null)
        {
            TakeBack(true);
            return;
        }

        var inventory = InventoryManager.Instance;
        var item = inventory.Selected;
        if (item == null) return;

        inventory.Remove(item);
        Placed = item;
        item.PlaceAt(anchor, this);
        AudioManager.Instance.Play(placeSfx);
        Changed?.Invoke(this);
    }

    public void TakeBack(bool notify)
    {
        if (Placed == null) return;

        var item = Placed;
        Placed = null;
        item.ReturnToInventory();
        if (notify) Changed?.Invoke(this);
    }
}

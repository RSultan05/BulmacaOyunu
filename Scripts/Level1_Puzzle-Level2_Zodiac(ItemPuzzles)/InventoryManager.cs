using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }

    public event Action Changed;

    private readonly List<PickupItem> items = new List<PickupItem>();

    public IReadOnlyList<PickupItem> Items => items;
    public PickupItem Selected { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void Add(PickupItem item)
    {
        if (items.Contains(item)) return;
        items.Add(item);
        Changed?.Invoke();
    }

    public void Remove(PickupItem item)
    {
        items.Remove(item);
        if (Selected == item) Selected = null;
        Changed?.Invoke();
    }

    public void Select(PickupItem item)
    {
        Selected = item;
        Changed?.Invoke();
    }

    public void ClearSelection()
    {
        if (Selected == null) return;
        Selected = null;
        Changed?.Invoke();
    }
}

using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private Transform container;
    [SerializeField] private InventorySlotUI slotPrefab;

    private void Start()
    {
        InventoryManager.Instance.Changed += Rebuild;
        Rebuild();
    }

    private void OnDestroy()
    {
        if (InventoryManager.Instance != null)
            InventoryManager.Instance.Changed -= Rebuild;
    }

    private void Rebuild()
    {
        foreach (Transform child in container) Destroy(child.gameObject);

        var inventory = InventoryManager.Instance;
        foreach (var item in inventory.Items)
        {
            var slot = Instantiate(slotPrefab, container);
            slot.Setup(item, item == inventory.Selected, OnSlotClicked);
        }
    }

    private void OnSlotClicked(PickupItem item)
    {
        var inventory = InventoryManager.Instance;

        if (inventory.Selected == item) inventory.ClearSelection();
        else inventory.Select(item);
    }
}

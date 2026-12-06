using System;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image highlight;
    [SerializeField] private Button button;

    public void Setup(PickupItem item, bool selected, Action<PickupItem> onClick)
    {
        icon.sprite = item.Icon;
        highlight.enabled = selected;
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick(item));
    }
}

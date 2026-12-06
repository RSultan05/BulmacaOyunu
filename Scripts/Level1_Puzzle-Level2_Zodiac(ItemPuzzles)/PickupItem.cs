using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemId;
    [SerializeField] private Sprite icon;
    [SerializeField] private Vector3 placedEulerOffset;
    [SerializeField] private Vector3 placedPositionOffset;

    public string ItemId => itemId;
    public Sprite Icon => icon;
    private ItemSlot currentSlot;
    private Collider[] colliders;
    private Quaternion startRotation;

    private void Awake()
    {
        colliders = GetComponentsInChildren<Collider>(true);
        startRotation = transform.rotation;
    }

    public void OnClicked()
    {
        if (currentSlot != null) return;
        AudioManager.Instance.PlayItemPickup();
        AddToInventoryAndHide();
    }

    public void PlaceAt(Transform anchor, ItemSlot slot)
    {
        currentSlot = slot;

        transform.SetPositionAndRotation(anchor.position, startRotation * Quaternion.Euler(placedEulerOffset));
        gameObject.SetActive(true);

        AlignBaseTo(anchor.position);
        transform.position += anchor.rotation * placedPositionOffset;

        SetColliders(false);
    }

    public void ReturnToInventory()
    {
        currentSlot = null;
        SetColliders(true);
        AddToInventoryAndHide();
    }

    private void AddToInventoryAndHide()
    {
        InventoryManager.Instance.Add(this);
        gameObject.SetActive(false);
    }

    private void AlignBaseTo(Vector3 point)
    {
        var renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);

        Vector3 baseCenter = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        transform.position += point - baseCenter;
    }

    private void SetColliders(bool value)
    {
        foreach (var c in colliders) c.enabled = value;
    }
}

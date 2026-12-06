using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InteractionController : MonoBehaviour
{
    private const float MaxRayDistance = 50f;

    [SerializeField] private float reach = 3.5f;

    private void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame) return;
        if (MapUI.IsOpen || QuitConfirmUI.IsOpen) return;
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;

        IInteractable target = FindTarget(mouse.position.ReadValue());

        if (!(target is IItemReceiver) && InventoryManager.Instance != null)
            InventoryManager.Instance.ClearSelection();

        target?.OnClicked();
    }

    private IInteractable FindTarget(Vector2 screenPosition)
    {
        Camera cam = Camera.main;
        if (cam == null) return null;

        Ray ray = cam.ScreenPointToRay(screenPosition);
        RaycastHit[] hits = Physics.RaycastAll(ray, MaxRayDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

        foreach (var hit in hits)
        {
            if (hit.transform.IsChildOf(transform)) continue;

            if (HorizontalDistance(transform.position, hit.point) > reach) return null;
            return hit.collider.GetComponentInParent<IInteractable>();
        }

        return null;
    }

    private static float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}

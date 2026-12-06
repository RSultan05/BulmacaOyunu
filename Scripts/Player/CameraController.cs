using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    private const float MaxDeltaPerFrame = 100f;

    [Header("Hedef")]
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 pivotOffset = new Vector3(0f, 1.6f, 0f);
    [SerializeField] private float distance = 4f;

    [Header("Bakış")]
    [SerializeField] private float sensitivity = 0.12f;
    [SerializeField] private float minPitch = -15f;
    [SerializeField] private float maxPitch = 60f;
    [SerializeField] private float rotationSmoothing = 25f;

    [Header("Takip")]
    [SerializeField] private float followSmoothTime = 0.08f;

    [Header("Çarpışma")]
    [SerializeField] private float collisionRadius = 0.25f;
    [SerializeField] private float minDistance = 0.6f;
    [SerializeField] private float distanceRecoverSpeed = 6f;

    private float yaw, pitch;
    private float currentYaw, currentPitch;
    private Vector3 smoothedPivot;
    private Vector3 pivotVelocity;
    private float currentDistance;
    private bool wasLooking;
    private bool initialized;

    private void Start()
    {
        if (initialized) return;

        Vector3 euler = transform.eulerAngles;
        yaw = currentYaw = euler.y;
        pitch = currentPitch = Mathf.Clamp(NormalizeAngle(euler.x), minPitch, maxPitch);

        currentDistance = distance;
        smoothedPivot = target.position + pivotOffset;
    }

    public void SnapToTarget(float yawDegrees)
    {
        initialized = true;
        yaw = currentYaw = yawDegrees;
        pitch = currentPitch = Mathf.Clamp(NormalizeAngle(transform.eulerAngles.x), minPitch, maxPitch);

        smoothedPivot = target.position + pivotOffset;
        pivotVelocity = Vector3.zero;
        currentDistance = distance;

        PositionCamera();
    }

    private void LateUpdate()
    {
        HandleLookInput();
        SmoothRotation();
        UpdatePivot();
        PositionCamera();
    }

    private void HandleLookInput()
    {
        var mouse = Mouse.current;
        bool wantsLook = !MapUI.IsOpen && !QuitConfirmUI.IsOpen && mouse != null && mouse.rightButton.isPressed;

        if (wantsLook)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (wasLooking)
            {
                Vector2 delta = Vector2.ClampMagnitude(mouse.delta.ReadValue(), MaxDeltaPerFrame);
                yaw += delta.x * sensitivity;
                pitch = Mathf.Clamp(pitch - delta.y * sensitivity, minPitch, maxPitch);
            }
        }
        else if (Cursor.lockState != CursorLockMode.None)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        wasLooking = wantsLook;
    }

    private void SmoothRotation()
    {
        float t = 1f - Mathf.Exp(-rotationSmoothing * Time.deltaTime);
        currentYaw = Mathf.LerpAngle(currentYaw, yaw, t);
        currentPitch = Mathf.Lerp(currentPitch, pitch, t);
    }

    private void UpdatePivot()
    {
        Vector3 desiredPivot = target.position + pivotOffset;
        smoothedPivot = Vector3.SmoothDamp(smoothedPivot, desiredPivot, ref pivotVelocity, followSmoothTime);
    }

    private void PositionCamera()
    {
        Quaternion rotation = Quaternion.Euler(currentPitch, currentYaw, 0f);
        Vector3 direction = rotation * Vector3.back;

        float allowedDistance = GetAllowedDistance(smoothedPivot, direction);

        if (allowedDistance < currentDistance) currentDistance = allowedDistance;
        else currentDistance = Mathf.MoveTowards(currentDistance, allowedDistance, distanceRecoverSpeed * Time.deltaTime);

        transform.SetPositionAndRotation(smoothedPivot + direction * currentDistance, rotation);
    }

    private float GetAllowedDistance(Vector3 origin, Vector3 direction)
    {
        float result = distance;

        RaycastHit[] hits = Physics.SphereCastAll(origin, collisionRadius, direction, distance,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        foreach (var hit in hits)
        {
            if (hit.transform.IsChildOf(target)) continue;
            if (hit.distance <= 0.0001f) continue;
            if (hit.distance < result) result = hit.distance;
        }

        return Mathf.Max(result, minDistance);
    }

    private static float NormalizeAngle(float angle)
    {
        return angle > 180f ? angle - 360f : angle;
    }
}

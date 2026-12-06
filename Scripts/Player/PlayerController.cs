using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float acceleration = 20f;
    [SerializeField] private float deceleration = 30f;
    [SerializeField] private float rotationSmoothing = 12f;
    [SerializeField] private float gravity = -20f;

    private CharacterController cc;
    private Vector3 horizontalVelocity;
    private float verticalVelocity;

    public float NormalizedSpeed
    {
        get
        {
            Vector3 v = cc.velocity;
            return new Vector3(v.x, 0f, v.z).magnitude / walkSpeed;
        }
    }

    private void Awake() => cc = GetComponent<CharacterController>();

    private void Update()
    {
        Vector3 desiredDirection = GetCameraRelativeDirection(ReadInput());

        UpdateHorizontalVelocity(desiredDirection);
        RotateTowards(desiredDirection);
        ApplyGravity();

        Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
    }

    private Vector2 ReadInput()
    {
        var kb = Keyboard.current;
        if (MapUI.IsOpen || QuitConfirmUI.IsOpen || kb == null) return Vector2.zero;

        float x = 0f, y = 0f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) x += 1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) x -= 1f;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) y += 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) y -= 1f;

        return Vector2.ClampMagnitude(new Vector2(x, y), 1f);
    }

    private Vector3 GetCameraRelativeDirection(Vector2 input)
    {
        Camera cam = Camera.main;
        if (input == Vector2.zero || cam == null) return Vector3.zero;

        Vector3 forward = cam.transform.forward;
        forward.y = 0f;
        forward = forward.sqrMagnitude > 0.0001f ? forward.normalized : transform.forward;

        Vector3 right = cam.transform.right;
        right.y = 0f;
        right = right.sqrMagnitude > 0.0001f ? right.normalized : transform.right;

        return forward * input.y + right * input.x;
    }

    private void UpdateHorizontalVelocity(Vector3 desiredDirection)
    {
        Vector3 targetVelocity = desiredDirection * walkSpeed;
        float rate = desiredDirection.sqrMagnitude > 0.0001f ? acceleration : deceleration;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.deltaTime);
    }

    private void RotateTowards(Vector3 desiredDirection)
    {
        if (desiredDirection.sqrMagnitude < 0.0001f) return;

        Quaternion target = Quaternion.LookRotation(desiredDirection, Vector3.up);
        float t = 1f - Mathf.Exp(-rotationSmoothing * Time.deltaTime);
        transform.rotation = Quaternion.Slerp(transform.rotation, target, t);
    }

    private void ApplyGravity()
    {
        if (cc.isGrounded && verticalVelocity < 0f) verticalVelocity = -2f;
        verticalVelocity += gravity * Time.deltaTime;
    }
}

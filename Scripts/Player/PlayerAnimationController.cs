using UnityEngine;

[RequireComponent(typeof(PlayerController))]
public class PlayerAnimationController : MonoBehaviour
{
    private const float DampTime = 0.1f;
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private Animator animator;
    private PlayerController controller;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        controller = GetComponent<PlayerController>();
        animator.applyRootMotion = false;
    }

    private void Update()
    {
        animator.SetFloat(SpeedHash, controller.NormalizedSpeed, DampTime, Time.deltaTime);
    }
}

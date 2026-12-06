using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerRespawn : MonoBehaviour
{
    private CharacterController cc;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public void Respawn()
    {
        cc.enabled = false;
        transform.SetPositionAndRotation(startPosition, startRotation);
        cc.enabled = true;
    }
}

using UnityEngine;

public class FloorFinishTrigger : MonoBehaviour
{
    [SerializeField] private Door exitDoor;

    private bool used;

    private void OnTriggerEnter(Collider other)
    {
        if (used || !other.CompareTag("Player")) return;

        used = true;
        exitDoor.Unlock();
    }
}

using UnityEngine;

public class QuitDoor : MonoBehaviour, IInteractable
{
    public void OnClicked() => QuitConfirmUI.Instance.Show();
}

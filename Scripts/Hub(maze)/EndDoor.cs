using System.Collections;
using UnityEngine;

public class EndDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private int totalLevels = 3;

    private bool locked = true;
    private bool loading;

    public void ApplyState()
    {
        bool wasLocked = locked;
        locked = !AllLevelsCompleted();

        if (wasLocked && !locked) AudioManager.Instance.PlayDoorUnlock();
    }

    public void OnClicked()
    {
        if (locked)
        {
            AudioManager.Instance.PlayLockedDoor();
            return;
        }

        if (loading) return;
        StartCoroutine(OpenAndLoad());
    }

    private IEnumerator OpenAndLoad()
    {
        loading = true;
        yield return new WaitForSeconds(AudioManager.Instance.PlayDoorOpenForTransition());
        SceneLoader.LoadEnd();
    }

    private bool AllLevelsCompleted()
    {
        for (int i = 0; i < totalLevels; i++)
            if (!GameProgress.Instance.IsCompleted(i)) return false;
        return true;
    }
}

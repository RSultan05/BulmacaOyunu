using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField] private int levelIndex;

    private bool locked = true;
    private bool exiting;

    public void Unlock()
    {
        locked = false;
        AudioManager.Instance.PlayDoorUnlock();
    }

    public void OnClicked()
    {
        if (locked)
        {
            AudioManager.Instance.PlayLockedDoor();
            return;
        }

        if (exiting) return;
        StartCoroutine(ExitLevel());
    }

    private IEnumerator ExitLevel()
    {
        exiting = true;

        var progress = GameProgress.Instance;
        progress.MarkCompleted(levelIndex);
        progress.LastLevelIndex = levelIndex;

        yield return new WaitForSeconds(AudioManager.Instance.PlayDoorOpenForTransition());
        SceneLoader.LoadHub();
    }
}

using System.Collections;
using UnityEngine;

public class LevelDoor : MonoBehaviour, IInteractable
{
    [SerializeField] private int levelIndex;

    private bool locked = true;
    private bool loading;

    public void ApplyState()
    {
        locked = !(levelIndex == 0 || GameProgress.Instance.IsCompleted(levelIndex - 1));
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
        SceneLoader.LoadLevel(levelIndex);
    }
}

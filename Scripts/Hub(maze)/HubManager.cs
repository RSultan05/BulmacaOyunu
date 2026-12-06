using UnityEngine;

public class HubManager : MonoBehaviour
{
    [SerializeField] private LevelDoor[] levelDoors;
    [SerializeField] private EndDoor endDoor;
    [SerializeField] private Transform[] levelSpawnPoints;

    private void Start()
    {
        foreach (var d in levelDoors) d.ApplyState();
        endDoor.ApplyState();
        SpawnAtLastDoor();
    }

    private void SpawnAtLastDoor()
    {
        int last = GameProgress.Instance.LastLevelIndex;
        if (last < 0 || last >= levelSpawnPoints.Length) return;

        Transform point = levelSpawnPoints[last];
        Transform player = GameObject.FindGameObjectWithTag("Player").transform;

        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.SetPositionAndRotation(point.position, point.rotation);
        cc.enabled = true;

        Camera.main.GetComponent<CameraController>().SnapToTarget(point.eulerAngles.y);
    }
}

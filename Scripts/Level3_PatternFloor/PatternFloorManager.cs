using UnityEngine;

public class PatternFloorManager : MonoBehaviour
{
    [SerializeField] private AudioClip wrongSfx;

    private PlayerRespawn playerRespawn;

    private void Start()
    {
        var player = GameObject.FindGameObjectWithTag("Player");
        playerRespawn = player.GetComponent<PlayerRespawn>();
        if (playerRespawn == null) playerRespawn = player.AddComponent<PlayerRespawn>();

        foreach (var tile in GetComponentsInChildren<PatternTile>())
            tile.OnStepped += OnTileStepped;
    }

    private void OnTileStepped(PatternTile tile)
    {
        if (tile.IsCorrect) return;

        AudioManager.Instance.Play(wrongSfx);
        playerRespawn.Respawn();
    }
}

using System.Collections.Generic;
using UnityEngine;

public class GameProgress : MonoBehaviour
{
    private static GameProgress instance;

    public static GameProgress Instance
    {
        get
        {
            if (instance == null)
                new GameObject("GameProgress").AddComponent<GameProgress>();
            return instance;
        }
    }

    private readonly HashSet<int> completed = new HashSet<int>();

    public int LastLevelIndex { get; set; } = -1;
    public bool HasStartedGame { get; set; }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void MarkCompleted(int levelIndex) => completed.Add(levelIndex);

    public bool IsCompleted(int levelIndex) => completed.Contains(levelIndex);
}

using UnityEngine.SceneManagement;

public static class SceneLoader
{
    private const string HubScene = "Hub";
    private const string EndScene = "End";

    private static readonly string[] LevelScenes =
    {
        "Level1_PlatformPuzzle",
        "Level2_Zodiac",
        "Level3_PatternFloor"
    };

    public static void LoadLevel(int levelIndex)
    {
        if (levelIndex < 0 || levelIndex >= LevelScenes.Length) return;
        SceneManager.LoadScene(LevelScenes[levelIndex]);
    }

    public static void LoadHub() => SceneManager.LoadScene(HubScene);

    public static void LoadEnd() => SceneManager.LoadScene(EndScene);
}

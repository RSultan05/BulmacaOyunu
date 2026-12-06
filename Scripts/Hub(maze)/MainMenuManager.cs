using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    public static MainMenuManager Instance { get; private set; }
    public static bool IsMenuOpen => Instance != null && Instance.menuOpen;

    [Header("Kameralar")]
    [SerializeField] private Camera menuCamera;
    [SerializeField] private Camera gameCamera;

    [Header("Menü açıkken kapalı tutulacak scriptler")]
    [SerializeField] private Behaviour[] disableWhileMenu;

    [Header("Arayüz")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private GameObject howToPlayPanel;
    [SerializeField] private Button startButton;
    [SerializeField] private Button howToPlayButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button closeHowToPlayButton;

    private bool menuOpen;

    private void Awake()
    {
        Instance = this;

        startButton.onClick.AddListener(OnStartClicked);
        howToPlayButton.onClick.AddListener(OpenHowToPlay);
        quitButton.onClick.AddListener(OnQuitClicked);
        closeHowToPlayButton.onClick.AddListener(CloseHowToPlay);

        var progress = GameProgress.Instance;
        if (progress.HasStartedGame || progress.LastLevelIndex >= 0) BeginGameplay();
        else EnterMenu();
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (menuOpen && howToPlayPanel.activeSelf && kb != null && kb.escapeKey.wasPressedThisFrame)
            CloseHowToPlay();
    }

    private void EnterMenu()
    {
        menuOpen = true;
        SetGameScripts(false);

        gameCamera.gameObject.SetActive(false);
        menuCamera.gameObject.SetActive(true);

        menuPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    private void BeginGameplay()
    {
        menuOpen = false;

        menuCamera.gameObject.SetActive(false);
        gameCamera.gameObject.SetActive(true);

        menuPanel.SetActive(false);
        howToPlayPanel.SetActive(false);

        SetGameScripts(true);
    }

    private void OnStartClicked()
    {
        GameProgress.Instance.HasStartedGame = true;
        BeginGameplay();
    }

    private void OpenHowToPlay()
    {
        howToPlayPanel.SetActive(true);
        menuPanel.SetActive(false);
    }

    private void CloseHowToPlay()
    {
        howToPlayPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    private void OnQuitClicked()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void SetGameScripts(bool enabled)
    {
        foreach (var b in disableWhileMenu) b.enabled = enabled;
    }
}

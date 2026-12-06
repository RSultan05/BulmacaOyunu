using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class QuitConfirmUI : MonoBehaviour
{
    public static QuitConfirmUI Instance { get; private set; }
    public static bool IsOpen => Instance != null && Instance.isOpen;

    [SerializeField] private GameObject panel;
    [SerializeField] private Button yesButton;
    [SerializeField] private Button noButton;

    private bool isOpen;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        yesButton.onClick.AddListener(Confirm);
        noButton.onClick.AddListener(Close);
    }

    private void Update()
    {
        var kb = Keyboard.current;
        if (isOpen && kb != null && kb.escapeKey.wasPressedThisFrame) Close();
    }

    public void Show()
    {
        isOpen = true;
        panel.SetActive(true);
    }

    private void Close()
    {
        isOpen = false;
        panel.SetActive(false);
    }

    private void Confirm()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class MapUI : MonoBehaviour
{
    public static MapUI Instance { get; private set; }
    public static bool IsOpen => Instance != null && Instance.isOpen;

    [SerializeField] private GameObject panel;

    private bool isOpen;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    private void Update()
    {
        if (QuitConfirmUI.IsOpen || MainMenuManager.IsMenuOpen) return;

        var kb = Keyboard.current;
        if (kb == null || !kb.mKey.wasPressedThisFrame) return;

        isOpen = !isOpen;
        panel.SetActive(isOpen);
    }
}

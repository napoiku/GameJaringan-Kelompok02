using UnityEngine;
using UnityEngine.UI;

public class PanelNavigationUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject targetPanel; // Contoh: LeaderboardPanel

    [Header("Buttons")]
    [SerializeField] private Button openTargetButton; // Tombol di Main Menu untuk buka panel kedua
    [SerializeField] private Button backButton;       // Tombol Back di panel kedua untuk kembali ke Main Menu

    [Header("Initial State")]
    [SerializeField] private bool startOnMainMenu = true;

    private void Awake()
    {
        if (openTargetButton != null)
            openTargetButton.onClick.AddListener(OpenTargetPanel);

        if (backButton != null)
            backButton.onClick.AddListener(BackToMainMenu);
    }

    private void Start()
    {
        if (startOnMainMenu)
        {
            BackToMainMenu();
        }
    }

    public void OpenTargetPanel()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (targetPanel != null) targetPanel.SetActive(true);
    }

    public void BackToMainMenu()
    {
        if (targetPanel != null) targetPanel.SetActive(false);
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
    }

    private void OnDestroy()
    {
        if (openTargetButton != null)
            openTargetButton.onClick.RemoveListener(OpenTargetPanel);

        if (backButton != null)
            backButton.onClick.RemoveListener(BackToMainMenu);
    }
}
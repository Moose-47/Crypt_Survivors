using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CanvasManager : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject mainMenuPanel;
    public Button startGameBtn;
    public Button settingFromMainMenuBtn;
    public Button creditsBtn;
    public Button quitGameBtn;

    [Header("Settings Menu")]
    public GameObject settingsPanel;
    public Button backFromSettingsBtn;

    [Header("Credits Menu")]
    public GameObject creditsPanel;
    public Button backFromCreditsBtn;

    private GameObject previousPanel;
    private bool inGame => SceneManager.GetActiveScene().name != "MainMenu";

    void Start()
    {
        // Main Menu
        if (startGameBtn) startGameBtn.onClick.AddListener(StartGame);
        if (settingFromMainMenuBtn) settingFromMainMenuBtn.onClick.AddListener(() => OpenSettings(mainMenuPanel));
        if (creditsBtn) creditsBtn.onClick.AddListener(OpenCredits);
        if (quitGameBtn) quitGameBtn.onClick.AddListener(QuitGame);

        // Settings
        if (backFromSettingsBtn) backFromSettingsBtn.onClick.AddListener(CloseSettings);

        // Credits
        if (backFromCreditsBtn) backFromCreditsBtn.onClick.AddListener(CloseCredits);

        if (!inGame)
        {
            ShowOnly(mainMenuPanel);
        }
        else
        {
            ShowOnly(null);
        }
    }

    private void StartGame()
    {
        SceneManager.LoadScene("Level 1");
    }

    private void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OpenSettings(GameObject fromPanel)
    {
        previousPanel = fromPanel;
        ShowOnly(settingsPanel);
    }

    private void CloseSettings()
    {
        ShowOnly(previousPanel);
    }

    private void OpenCredits()
    {
        ShowOnly(creditsPanel);
    }

    private void CloseCredits()
    {
        ShowOnly(mainMenuPanel);
    }

    private void ShowOnly(GameObject panelToShow)
    {
        mainMenuPanel?.SetActive(panelToShow == mainMenuPanel);
        settingsPanel?.SetActive(panelToShow == settingsPanel);
        creditsPanel?.SetActive(panelToShow == creditsPanel);
    }
}

using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseMenuCanvas;
    public Button resumeButton;
    public Button pauseMenuSettingsBtn;
    public Button mainMenuBtn;
    public GameObject settingsPanel;

    public Button backFromSettingsBtn;

    void Start()
    {
        if (resumeButton) resumeButton.onClick.AddListener(ResumeGame);
        if (pauseMenuSettingsBtn) pauseMenuSettingsBtn.onClick.AddListener(OpenSettings);
        if (mainMenuBtn) mainMenuBtn.onClick.AddListener(ReturnToMainMenu);
        if (backFromSettingsBtn) backFromSettingsBtn.onClick.AddListener(BackToPause);
        pauseMenuCanvas?.SetActive(false);
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !settingsPanel.activeSelf && Time.timeScale != 0) ShowPauseMenu();
    }
    public void ShowPauseMenu()
    {
        Time.timeScale = 0f;
        pauseMenuCanvas?.SetActive(true);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;
        pauseMenuCanvas.SetActive(false);
    }

    private void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        if (GameManager.Instance != null) Destroy(GameManager.Instance.gameObject);
        SceneManager.LoadScene("MainMenu");
    }

    private void BackToPause()
    {
        settingsPanel.SetActive(false);
        pauseMenuCanvas.SetActive(true);
    }
    private void OpenSettings()
    {
        settingsPanel.SetActive(true);
        pauseMenuCanvas.SetActive(false);
    }
}

using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialPanel : MonoBehaviour
{
    [Header("Tutorial")]
    public GameObject tutorialPanel;
    public Button startGameBtn;

    void Start()
    {
        if (startGameBtn) startGameBtn.onClick.AddListener(StartGame);
        tutorialPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    private void StartGame()
    {
        Time.timeScale = 1f;
        tutorialPanel.SetActive(false);
    }
}

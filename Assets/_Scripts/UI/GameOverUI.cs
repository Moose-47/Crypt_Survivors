using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverUI : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI waveTxt;
    public TextMeshProUGUI scoreTxt;

    public Button mainMenuBtn;
    public Button tryAgainBtn;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            waveTxt.text = $"You Survived Until Wave {GameManager.Instance.waveCount}";
            scoreTxt.text = $"Score: {GameManager.Instance.Score}";
        }
        mainMenuBtn.onClick.AddListener(MainMenu);
        tryAgainBtn.onClick.AddListener(TryAgain);
    }

    void MainMenu()
    {
        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }
        SceneManager.LoadScene("MainMenu");
    }
    void TryAgain()
    {
        if (GameManager.Instance != null)
        {
            Destroy(GameManager.Instance.gameObject);
        }
        SceneManager.LoadScene("Level 1");        
    }
}

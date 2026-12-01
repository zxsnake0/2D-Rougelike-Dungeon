using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject optionsPanel;

    [Header("UI Text")]
    [SerializeField] private TextMeshProUGUI highScoreText;

    [Header("Scene Settings")]
    [SerializeField] private string firstLevelSceneName = "Dungeon";

    private const string HighScoreKey = "HighScore";

    private void Start()
    {
        UpdateHighScoreUI();
    }

    public void UpdateHighScoreUI()
    {
        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + savedHighScore;
        }
    }

    public void StartRun()
    {
        SceneManager.LoadScene(firstLevelSceneName);
    }

    public void ToggleOptions(bool isOpen)
    {
        mainMenuPanel.SetActive(!isOpen);
        optionsPanel.SetActive(isOpen);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}
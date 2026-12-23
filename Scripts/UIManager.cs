using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// UIManager.cs
/// 
/// Manages all UI elements including instructions and win screen.
/// Handles button interactions.
/// 
/// ATTACH THIS SCRIPT TO: Empty GameObject named "UIManager"
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Text instructionText;     // Text showing "Reach the Finish"
    [SerializeField] private Text winText;             // Text showing "YOU WIN"
    [SerializeField] private GameObject winPanel;      // Panel containing win UI
    [SerializeField] private Button restartButton;     // Restart button
    [SerializeField] private Button quitButton;        // Quit button

    void Start()
    {
        // Setup instruction text
        if (instructionText != null)
        {
            instructionText.text = "Reach the Finish!\n\nControls: WASD or Arrow Keys";
        }

        // Setup win panel (hidden at start)
        if (winPanel != null)
        {
            winPanel.SetActive(false);
        }

        // Connect buttons to methods
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartGame);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(QuitGame);
        }
    }

    void RestartGame()
    {
        Debug.Log("Restarting game...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }

    public void ShowWinScreen()
    {
        if (winPanel != null)
        {
            winPanel.SetActive(true);
            if (winText != null)
            {
                winText.text = "YOU WIN!\n\nCongratulations!";
            }
        }
    }
}

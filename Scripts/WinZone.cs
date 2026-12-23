using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// WinZone.cs
/// 
/// Detects when the player ball enters the finish zone.
/// Displays "YOU WIN" message and allows scene restart.
/// 
/// ATTACH THIS SCRIPT TO: FinishZone (Cube GameObject set as Trigger)
/// </summary>
public class WinZone : MonoBehaviour
{
    [Header("Win Zone Settings")]
    [SerializeField] private GameObject winUIPanel;  // Reference to UI Panel with "YOU WIN" text

    private bool hasWon = false;                      // Track if player has already won

    void Start()
    {
        // Make sure UI panel is hidden at start
        if (winUIPanel != null)
        {
            winUIPanel.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Check if colliding object is the player ball
        if (other.CompareTag("Player") && !hasWon)
        {
            // Mark as won to prevent multiple triggers
            hasWon = true;

            // Display win UI
            if (winUIPanel != null)
            {
                winUIPanel.SetActive(true);
            }

            // Print to console
            Debug.Log("YOU WIN! Congratulations!");

            // Freeze player movement (optional)
            Rigidbody playerRb = other.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                playerRb.velocity = Vector3.zero;
                playerRb.isKinematic = true;
            }
        }
    }

    // Call this method from UI button to restart scene
    public void RestartGame()
    {
        Time.timeScale = 1f; // Ensure time is running
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Call this method from UI button to quit game
    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}

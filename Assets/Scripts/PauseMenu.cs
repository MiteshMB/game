using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [Header("UI Panel Reference")]
    public GameObject pauseMenuPanel; 
    
    private bool isPaused = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        pauseMenuPanel.SetActive(true);
        Time.timeScale = 0f; // Freeze all physics/animations
    }

    public void ResumeGame()
    {
        isPaused = false;
        pauseMenuPanel.SetActive(false);
        Time.timeScale = 1f; // Restore game clock fully
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f; // 🚨 CRITICAL UNFREEZE
        if (GameManager.instance != null)
        {
            GameManager.instance.RestartGame();
        }
        else
        {
            SceneManager.LoadScene("Gameplay");
        }
    }

    public void GoToMainMenu()
{
    // 🚨 THE CRITICAL UNFREEZE: Forces Unity's master timeline clock back to normal 
    // before leaving the gameplay scene so the menu doesn't freeze!
    Time.timeScale = 1f; 
    
    // Reset game manager alive properties if it exists
    if (GameManager.instance != null)
    {
        GameManager.instance.isAlive = true;
    }

    UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
}
}

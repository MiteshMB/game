using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public void ClickedPlayAgain()
    {
        Time.timeScale = 1f; // Force unfreeze timeline clock paths
        if (GameManager.instance != null)
        {
            GameManager.instance.RestartGame();
        }
        else
        {
            SceneManager.LoadScene("Gameplay");
        }
    }

    public void ClickedMainMenu()
    {
        Time.timeScale = 1f; // 🚨 Force unfreeze timeline clock paths cleanly
        SceneManager.LoadScene("MainMenu");
    }
}

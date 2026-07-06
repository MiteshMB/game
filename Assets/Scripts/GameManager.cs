using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Primitive State Vectors")]
    public int score = 0;
    public int scoreMultiplier = 1;
    public float gameSpeed = 6f;
    public bool isAlive = true;

    [Header("Difficulty Ramp Scalars")]
    public float baseMaxSpeed = 20f;
    public float speedAccelerationRate = 0.15f; 
    
    private float scoreAccumulator = 0f;

    void Awake()
    {
        if (instance != null) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (!isAlive) return;

        if (gameSpeed < baseMaxSpeed)
        {
            gameSpeed += speedAccelerationRate * Time.deltaTime;
        }

        scoreAccumulator += Time.deltaTime * gameSpeed * 0.1f;
        if (scoreAccumulator >= 1f)
        {
            AddScore(Mathf.FloorToInt(scoreAccumulator));
            scoreAccumulator = 0f;
        }

        UpdateMultiplierLogic();
    }

    public void AddScore(int amount)
    {
        score += amount * scoreMultiplier;
    }

    private void UpdateMultiplierLogic()
    {
        if (score > 1000) scoreMultiplier = 4;
        else if (score > 500) scoreMultiplier = 3;
        else if (score > 150) scoreMultiplier = 2;
        else scoreMultiplier = 1;
    }

    public void PlayerDied()
    {
        isAlive = false;
        gameSpeed = 0f; 
        
        // 🚨 TIMELINE RESET FIX: Clear out pause deadlocks before scene tracking shifts
        Time.timeScale = 1f; 
        SceneManager.LoadScene("GameOver");
    }

    public void RestartGame()
    {
        score = 0;
        scoreMultiplier = 1;
        gameSpeed = 6f;
        isAlive = true;
        
        // 🚨 TIMELINE RESET FIX: Explicit default velocity state override
        Time.timeScale = 1f; 
        SceneManager.LoadScene("Gameplay");
    }
}
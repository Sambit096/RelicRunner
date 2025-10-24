using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameSession : MonoBehaviour
{
    [Range(1, 7)]
    [SerializeField] int playerLives = 3;
    [SerializeField] int score = 0;
    
    [Range(1, 20)]          // 👈 This limits bullet count range in the Inspector
    [SerializeField] int startingBullets = 10;
    [SerializeField] TextMeshProUGUI livesText;
    [SerializeField] TextMeshProUGUI scoreText;
    [SerializeField] TextMeshProUGUI bulletsText;
    int currentBullets;
    int currentLives;
    void Awake()
    {
        int numGameSessions = FindObjectsOfType<GameSession>().Length;

        if(numGameSessions > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
        }
    }

    void Start()
    {
        currentLives= playerLives;
        livesText.text = currentLives.ToString();
        scoreText.text = score.ToString();
        currentBullets = startingBullets;
        bulletsText.text = currentBullets.ToString();
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        currentBullets = startingBullets;
        bulletsText.text = currentBullets.ToString();
        
    }
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void ProcessPlayerDeath()
    {
        if(currentLives > 1)
        {
            TakeLife();
        }
        else
        {
            // Go to Lose Screen and remember which level we lost on
            int failedLevelIndex = SceneManager.GetActiveScene().buildIndex;
            LevelLoader.LoadLoseScreenFrom(failedLevelIndex);
        }
    }

    public void AddToScore(int pointsToAdd)
    {
        score += pointsToAdd;
        scoreText.text = score.ToString();
    }

    // If the player dies, but the number of lives > 1 - back to the beginning of the current level
    void TakeLife()
    {
        currentLives--;
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
        livesText.text = currentLives.ToString();
    }

    //Update bullet count
    public void UseBullet()
    {
        if (currentBullets > 0)
        {
            currentBullets--;
            bulletsText.text = currentBullets.ToString();
        }
    }
    public int GetCurrentBullets()
    {
        return currentBullets;
    }
    
    // If the player loses ALL their lives - back to Level 1
    
    public void ResetForRestart()
    {

        currentBullets = startingBullets;
        currentLives = playerLives;
        if (livesText) livesText.text = currentLives.ToString();
    }
}

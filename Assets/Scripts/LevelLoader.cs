using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelLoader : MonoBehaviour {

    [SerializeField] int timeToWait = 4;
    int currentSceneIndex;
    // Persisted across scenes (no instance needed)
    public static int lastLevelIndex = -1;
	// Use this for initialization
	void Start () {
        currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (currentSceneIndex == 0)
        {
            StartCoroutine(WaitForTime());
        }
	}

    IEnumerator WaitForTime()
    {
        yield return new WaitForSeconds(timeToWait);
        LoadNextScene();
    }

    public void RestartScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Start Screen");
    }

     public void LoadControls()
    {
        SceneManager.LoadScene("Controls Screen");
    }


    // --- Called by LevelExit to go to the Win Screen and remember the level we just finished
    public static void LoadWinScreenFrom(int finishedLevelIndex)
    {
        lastLevelIndex = finishedLevelIndex;
        SceneManager.LoadScene("Win Screen");
    }

    // Call this when the player runs out of lives
    public static void LoadLoseScreenFrom(int failedLevelIndex)
    {
        lastLevelIndex = failedLevelIndex;
        SceneManager.LoadScene("Lose Screen");  
    }
    public void LoadStoredNextLevel()
    {
        if (lastLevelIndex < 0)
        {
            Debug.LogWarning("No stored level index. Loading Start Screen.");
            SceneManager.LoadScene("Start Screen");
            return;
        }

        int next = lastLevelIndex + 1;

        // If you want to wrap or go to credits when at the last level:
        if (next >= SceneManager.sceneCountInBuildSettings)
        {
            // e.g., go to Start Screen (or Credits)
            SceneManager.LoadScene("Start Screen");
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(next);
    }

    // Hook this to the "Restart" button on the Lose Screen
    public void RestartStoredLevel()
    {
        if (lastLevelIndex < 0)
        {
            Debug.LogWarning("No stored level index; sending to Start Screen.");
            SceneManager.LoadScene("Start Screen");
            return;
        }
        
        Time.timeScale = 1f;

        // Reset run stats if you persist GameSession
        var gs = FindObjectOfType<GameSession>();
        if (gs) gs.ResetForRestart();   


        SceneManager.LoadScene(lastLevelIndex);
    }
    public void LoadOptionsScreen()
    {
        SceneManager.LoadScene("Options Screen");
    }

    
    public void LoadNextScene()
    {
        SceneManager.LoadScene(currentSceneIndex + 1);
    }
	
    public void LoadLoseScene()
    {
        SceneManager.LoadScene("Lose Screen");
    }
    public void QuitGame()
    {
        Application.Quit();
    }

}

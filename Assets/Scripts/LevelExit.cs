using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            StartCoroutine(LoadWin());
    }

    System.Collections.IEnumerator LoadWin()
    {
        yield return new WaitForSecondsRealtime(levelLoadDelay);

        int finishedLevelIndex = SceneManager.GetActiveScene().buildIndex;

        var persist = FindObjectOfType<ScenePersist>();
        if (persist) persist.ResetScenePersist();

        LevelLoader.LoadWinScreenFrom(finishedLevelIndex);
    }
}

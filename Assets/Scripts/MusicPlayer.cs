using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MusicPlayer : MonoBehaviour
{[System.Serializable]
    public struct SceneMusic {
        public string sceneName;     // e.g., "Start Screen", "Level 1", "Options Screen"
        public AudioClip clip;
        public bool loop;
    }

    [Header("Music Map (scene → clip)")]
    [SerializeField] List<SceneMusic> musicForScenes = new List<SceneMusic>();

    [Header("Playback")]
    [SerializeField] float fadeSeconds = 0.8f;

    AudioSource audioSource;
    static MusicPlayer instance;
    float targetVolume = 0.8f;
    AudioClip currentClip;

    void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        DontDestroyOnLoad(gameObject);

        // init early so sceneLoaded callbacks can use it safely
        audioSource = GetComponent<AudioSource>();  
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.spatialBlend = 0f;        // 2D
        targetVolume = PlayerPrefsController.GetMasterVolume();
        audioSource.volume = 0f;              // we'll fade in

        // Play for the starting scene
        PlayForScene(SceneManager.GetActiveScene().name);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Switch music whenever the scene changes
        PlayForScene(scene.name);
    }

    // Public volume control (Options menu can call this)
    public void SetVolume(float volume)
    {
        targetVolume = Mathf.Clamp01(volume);
        PlayerPrefsController.SetMasterVolume(targetVolume); // optional, if you have this
        audioSource.volume = targetVolume;                   // snap if already playing
    }

    // --- Core ---
    void PlayForScene(string sceneName)
    {
        // Find mapping
        for (int i = 0; i < musicForScenes.Count; i++)
        {
            if (musicForScenes[i].sceneName == sceneName)
            {
                var next = musicForScenes[i].clip;
                if (next == null) return;

                if (currentClip == next && audioSource.isPlaying) return; // already correct

                StopAllCoroutines();
                StartCoroutine(FadeSwap(next, musicForScenes[i].loop));
                return;
            }
        }
        // No mapping found → optionally stop
        StopAllCoroutines();
        StartCoroutine(FadeOutThenStop());
    }

    IEnumerator FadeSwap(AudioClip nextClip, bool loop)
    {
        // Fade out current
        float startVol = audioSource.volume;
        for (float t = 0; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVol, 0f, t / fadeSeconds);
            yield return null;
        }
        audioSource.volume = 0f;

        // Swap & play
        currentClip = nextClip;
        audioSource.clip = nextClip;
        audioSource.loop = loop;
        audioSource.Play();

        // Fade in to targetVolume
        for (float t = 0; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(0f, targetVolume, t / fadeSeconds);
            yield return null;
        }
        audioSource.volume = targetVolume;
    }

    IEnumerator FadeOutThenStop()
    {
        if (audioSource == null) yield break;  // safety

        float startVol = audioSource.volume;
        for (float t = 0; t < fadeSeconds; t += Time.unscaledDeltaTime)
        {
            audioSource.volume = Mathf.Lerp(startVol, 0f, t / fadeSeconds);
            yield return null;
        }
        audioSource.Stop();
        audioSource.clip = null;
        currentClip = null;
    }

}

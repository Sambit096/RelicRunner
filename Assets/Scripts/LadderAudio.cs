using UnityEngine;

[RequireComponent(typeof(AudioSource), typeof(Collider2D))]
public class LadderAudio : MonoBehaviour
{
    [SerializeField] AudioClip ladderSFX;

    AudioSource src;
    int playersInside = 0;   // handles multiple colliders/overlaps cleanly

    void Awake()
    {
        src = GetComponent<AudioSource>();
        src.playOnAwake = false;
        if (ladderSFX != null) src.clip = ladderSFX;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playersInside++;
        if (!src.isPlaying && ladderSFX != null)
        {
            src.clip = ladderSFX;
            src.Play();              // starts immediately
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        playersInside = Mathf.Max(0, playersInside - 1);
        if (playersInside == 0 && src.isPlaying)
        {
            src.Stop();              // stops immediately
        }
    }
}

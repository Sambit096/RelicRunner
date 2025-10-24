using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikesAudio : MonoBehaviour
{
    [SerializeField] AudioClip spikesSFX;
   
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            AudioSource.PlayClipAtPoint(spikesSFX, Camera.main.transform.position);
        }
    }
    
    
}

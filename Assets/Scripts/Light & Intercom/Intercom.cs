using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Intercom : MonoBehaviour
{
    public SoundEmitter emitter;
    public AudioClip AudioClip;
    public AudioSource AudioSource;

    // Initialize the SoundEmitter in Awake
    void Awake()
    {
        emitter = GetComponent<SoundEmitter>();
    }

    // Method called by the button to play the intercom sound
    public void playIntercomSound()
    {
        emitter.EmitSound();  // Play the sound using the SoundEmitter
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Intercom : MonoBehaviour
{
    public SoundEmitter emitter;

    // Start is called before the first frame update
    void Awake()
    {
        emitter = GetComponent<SoundEmitter>();
    }

    public void playIntercomSound()
    {
        emitter.EmitSound();
    }
}

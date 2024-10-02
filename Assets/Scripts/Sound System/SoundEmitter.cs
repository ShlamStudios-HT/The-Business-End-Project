using UnityEngine;

public class SoundEmitter : MonoBehaviour
{
    public int soundLevel = 3;

    // Call this method to make a sound
    public void EmitSound()
    {
        SoundManager.Instance.MakeSound(transform.position, soundLevel);
    }

    // Example of triggering sound when the player interacts with an object
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            EmitSound();
        }
    }
}

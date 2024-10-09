using UnityEngine;
using UnityEngine.UI;

public class PhoneUI : MonoBehaviour
{
    public Intercom intercom;  // Reference to the Intercom

    // Method called by the button click event
    public void OnIntercomButtonPressed()
    {
        intercom.playIntercomSound();  // Trigger the intercom sound
    }
}

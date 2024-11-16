using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KeyPad : MonoBehaviour
{
    [SerializeField] private string ans;
    public TextMeshProUGUI screenText;
    public Boolean isLocked = true;

    //the correct number to get inside, must be manually edited by developer 
    public string unlockPassNum;

    public AudioSource audio;

    public AudioClip correctSound;
    public AudioClip incorrectSound;
    public AudioClip beepSound;

    // Update is called once per frame
    void Update()
    {
        screenText.text = ans;
        if(ans.Length>6)
        {
            ans = "";
        }

        //if(this.gameObject.GetComponentInChildren<Canvas>().isActiveAndEnabled)
        //{
        //    UnityEngine.Cursor.lockState = CursorLockMode.None;
        //}
    }

    public void Number(int number)
    {
        ans += number.ToString();
    }

    public void EnterAnswer()
    {
        if(ans == unlockPassNum)
        {
            Debug.Log("Door unlocked!");
            isLocked = false;
            //add code to unlock door here
            audio.clip = correctSound;
            audio.Play();
        }
        else
        {
            audio.clip = incorrectSound;
            audio.Play();
        }
        ans = "";
    }

    public void toggleCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        //if (Cursor.lockState == CursorLockMode.Locked || Cursor.lockState == CursorLockMode.Confined)
        //{
        //    Cursor.lockState = CursorLockMode.None;
        //}
        //else
        //{
        //    Cursor.lockState = CursorLockMode.Locked;
        //}
    }

    public void playSound()
    {
        audio.clip = beepSound;
        audio.Play();
    }
}

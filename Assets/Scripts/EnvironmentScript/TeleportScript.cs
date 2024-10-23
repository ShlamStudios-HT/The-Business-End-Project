using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class TeleportScript : MonoBehaviour, InteractInterface
{
    //input destination
    public Vector3 destination;
    public GameObject doorDestination;

    //whether the door is unlocked or not
    public Boolean isLock;
    public Boolean isSceneTransition;
    public String sceneName;

    //if the door requires a keypad then itll have the keypad tool, else it will use the key id
    public GameObject keypadAsset;
    public int keyID;

    public enum LockType { NoLock, Password, Key};
    [SerializeField] public LockType lockType;

    private void Awake()
    {
        if(destination == new Vector3(0,0, 0))
        {
            destination = doorDestination.transform.position;
        }
        switch (lockType) { 
            case LockType.NoLock:
                {
                    isLock = false;
                    break;
                }
            case LockType.Password:
                {
                    isLock = true;
                    keypadAsset.GetComponentInChildren<Canvas>().enabled = false;
                    break;
                }
            case LockType.Key:
                {
                    isLock = true;
                    break;
                }
        }
    }


    public void Interact(GameObject player)
    {
        if (isLock == false)
        {
            player.transform.position = doorDestination.transform.position;
        }
        if(isLock == false && isSceneTransition == true)
        {
            EventSystem.current.GetComponent<UniversalLevelManager>().currentLevel++;
            
            SceneManager.LoadScene(sceneName);
        }

        switch(lockType){
            case LockType.Password:
                {
                   if(isLock == true)
                    {
                        //place the keypad object here
                        keypadAsset.GetComponentInChildren<Canvas>().enabled = true;
                    }
                    else
                    {
                        keypadAsset.GetComponentInChildren<Canvas>().enabled = false;
                    }
                    break;
                }
        }
    }

    //accessed by the keypad or key objects to open the door
    public void unlockDoor()
    {
        switch (lockType)
        {
            case LockType.Password:
                {
                    //place the keypad object here
                    isLock = keypadAsset.GetComponent<KeyPad>().isLocked;
                    break;
                }
            case LockType.Key:
                {
                    //code to check inventory keys to see if any of them match up, not implemented yet 
                    break;
                }
        }
    }
}

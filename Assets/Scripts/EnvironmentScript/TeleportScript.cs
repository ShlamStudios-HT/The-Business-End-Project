using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportScript : MonoBehaviour, InteractInterface
{
    //input destination
    public Vector3 destination;
    public GameObject doorDestination;

    //whether the door is unlocked or not
    public Boolean isLock;

    //public int scenenum;
    public Boolean isSceneTransition;
    public String sceneName;
    public string nextSceneName;

    //if the door requires a keypad then itll have the keypad tool, else it will use the key id
    public GameObject keypadAsset;
    public int keyID;

    public enum LockType { NoLock, Password, Key};
    [SerializeField] public LockType lockType;

    private void Awake()
    {
        if(destination == new Vector3(0,0, 0) && doorDestination != null)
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
    GameObject FindSceneSpecificPlayer(string sceneName)
    {
        Scene Scenetest = SceneManager.GetSceneByName(sceneName);
        

        foreach(GameObject rootObj in Scenetest.GetRootGameObjects())
        {
            if (rootObj.CompareTag("Player" + sceneName))
            {
                return rootObj;
            }
            return rootObj;

        }
        return null;
    }

    
    public IEnumerator sceneChange(GameObject player, string sceneName)
    {
        UnityEngine.AsyncOperation loadOperation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        yield return loadOperation;
        Scene newActiveScene = SceneManager.GetSceneByName(sceneName);
       
        SceneManager.SetActiveScene(newActiveScene);
     

        UnityEngine.AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync("Level 0");
        yield return unloadOperation;
        player = FindSceneSpecificPlayer("Level 1");
    }
    //public IEnumerator scene2change(GameObject player)
    //{
    //    UnityEngine.AsyncOperation loadOperation = SceneManager.LoadSceneAsync("Level2", LoadSceneMode.Additive);
    //    yield return loadOperation;
    //    Scene newActiveScene = SceneManager.GetSceneByName("Level2");

    //    SceneManager.SetActiveScene(newActiveScene);
        

    //    UnityEngine.AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync("Level 1");
    //    yield return unloadOperation;
    //    player = FindSceneSpecificPlayer("Level2");
    //}
    //public IEnumerator scene3change(GameObject player)
    //{
    //    UnityEngine.AsyncOperation loadOperation = SceneManager.LoadSceneAsync("Tobecontinued", LoadSceneMode.Additive);
    //    yield return loadOperation;
    //    Scene newActiveScene = SceneManager.GetSceneByName("Tobecontinued");

    //    SceneManager.SetActiveScene(newActiveScene);
        

    //    UnityEngine.AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync("Level2");
    //    yield return unloadOperation;
    //    player = FindSceneSpecificPlayer("Tobecontinued");
    //}


    public void Interact(GameObject player)
    {
        if (player != null && isLock == false && isSceneTransition == true)
        {

            //StartCoroutine(sceneChange(player, nextSceneName));
            SceneManager.LoadScene(nextSceneName);

        }
        //if (player != null && isLock == false && isSceneTransition == true && scenenum == 2)
        //{

        //    StartCoroutine(scene2change(player));

        //}
        //if (player != null && isLock == false && isSceneTransition == true && scenenum == 3)
        //{

        //    StartCoroutine(scene3change(player));

        //}
        if (player != null && isLock == false && !isSceneTransition)
        {
            player.transform.position = doorDestination.transform.position;
        }
        

        switch(lockType){
            case LockType.Password:
                {
                   if(isLock == true)
                    {
                        //place the keypad object here
                        if(keypadAsset.GetComponentInChildren<Canvas>().isActiveAndEnabled)
                        {
                            keypadAsset.GetComponentInChildren<Canvas>().enabled = false;
                            Cursor.lockState = CursorLockMode.Locked;
                        }
                        else
                        {
                            keypadAsset.GetComponentInChildren<Canvas>().enabled = true;
                            Cursor.lockState = CursorLockMode.None;
                        }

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
                    Cursor.lockState = CursorLockMode.Locked;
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

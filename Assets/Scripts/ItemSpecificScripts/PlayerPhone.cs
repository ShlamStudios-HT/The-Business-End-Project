using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static UniversalLevelManager;
using static InputManager;

public class PlayerPhone : MonoBehaviour, IUseEvent
{
    public GameObject canvas;
    public bool isActive;

    public Button button;

    public int currentLevel;

    void Start()
    {   
    }

    void Awake()
    {
        canvas.gameObject.SetActive(isActive);
        button.Select();
    }
    public void Use()
    {
        Debug.Log("Phone is used ");
        if (!isActive)
        {
            canvas.gameObject.SetActive(true);
            isActive = true;
        }
        else
        {
            canvas.gameObject.SetActive(false);
            isActive = false;
            ExitPhone();
        }
    }

    public void Throw(int i, Vector3 player)
    {
        Debug.Log("You cannot throw this item. ");
        
    }

    public void ExitPhone()
    {
        FindAnyObjectByType<Player>().phoneActive = false;
        levelInstance.closeMap();
        inputManager.GetComponent<PlayerInput>().actions.FindActionMap("Gameplay").Enable();
        Destroy(this.gameObject);
    }

    //method for the intercom system, may need to make a new script but for now it is in here
    public void Intercom()
    {

    }

    //method for the light system to control what lights are on, may need new script but for now
    public void LightSystem()
    {
        if (levelInstance.floorMaps.Count > 0) {
            levelInstance.openMap();
        }
    }
}

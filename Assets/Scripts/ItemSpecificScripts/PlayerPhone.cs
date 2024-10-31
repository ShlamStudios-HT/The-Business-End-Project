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
    Player player;

    void Start()
    {   
    }

    void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>() ;
        canvas.gameObject.SetActive(isActive);
        button.Select();
    }
    public void Use()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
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
        player.phoneActive = false;
        if (levelInstance.floorMaps != null)
        {
            levelInstance.closeMap();
        }
        inputManager.GetComponent<PlayerInput>().actions.FindActionMap("Gameplay").Enable();
        Destroy(this.gameObject);
    }

    //method for the intercom system, may need to make a new script but for now it is in here
    public void Intercom()
    {
        if (levelInstance.floorMaps.Count > 0)
        {
            levelInstance.openMap();
        }
    }

    //method for the light system to control what lights are on, may need new script but for now
    public void LightSystem()
    {
        if (levelInstance.floorMaps.Count > 0) {
            levelInstance.openMap();
        }
    }
}

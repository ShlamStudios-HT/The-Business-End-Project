using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using static UniversalLevelManager;

public class InputManager : MonoBehaviour
{
    [SerializeField] public  PlayerInput playerManager;
    [SerializeField] public static InputManager inputManager;

    void Awake()
    {
        if (inputManager != null) {
            Destroy(this.gameObject);
        }
        else
        {
            inputManager = this;
            DontDestroyOnLoad(this.gameObject);
        }
        //playerManager = this.GetComponent<PlayerInput>();
        
    }

    public void switchMap()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (levelInstance.inCutscene)
        {
            playerManager.Gameplay.Disable();
        }

        if(playerManager == null)
        {
            //playerManager = this.GetComponent<PlayerInput>();
            //playerManager.ActivateInput();
            playerManager = FindAnyObjectByType<Player>().playerControls;
            playerManager.Gameplay.Enable();
            playerManager.QuickslotMap.Enable();
           // playerManager = FindAnyObjectByType<Player>().playerControls;
            FindAnyObjectByType<Player>().resetPlayerInputs();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [SerializeField] public static PlayerInput playerManager;
    [SerializeField] public static InputManager inputManager;

    void Awake()
    {
        if (inputManager != null) { 
            Destroy(inputManager);
        }
        else
        {
            inputManager = this;
            playerManager = this.GetComponent<PlayerInput>();
        }
    }

    public void switchMap()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

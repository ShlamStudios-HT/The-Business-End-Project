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
            Destroy(this.gameObject);
        }
        else
        {
            inputManager = this;
            DontDestroyOnLoad(this.gameObject);
        }
        playerManager = this.GetComponent<PlayerInput>();
    }

    public void switchMap()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

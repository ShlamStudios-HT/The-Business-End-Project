using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    //[Header("Input Action Asset")]
    [SerializeField] public InputActionAsset playerControls;

    [Header("Action Map Name References")]
    [SerializeField] private string actionMapName = "Player";

    [Header("Action Name References")]
    [SerializeField] private string pMove = "Move";
    [SerializeField] private string pHide = "Hide";
    [SerializeField] private string pThrow = "Throw";
    [SerializeField] private string pLook = "Look";
    [SerializeField] private string pInteract = "Interact";

    private InputAction moveAction;
    private InputAction hideAction;
    private InputAction interactAction;
    private InputAction lookAction;
    private InputAction throwAction;

    //Variables for the action that change when the button is pressed
    public Vector2 moveInput { get; private set; }


    Rigidbody2D rb;
    Animator anim;


    public int moveSpeed = 5;
    void Awake()
    {
        playerControls = this.GetComponent<PlayerInput>().actions;

        moveAction = playerControls.FindActionMap(actionMapName).FindAction(pMove);
        hideAction = playerControls.FindActionMap(actionMapName).FindAction(pHide);
        lookAction = playerControls.FindActionMap(actionMapName).FindAction(pLook);
        throwAction = playerControls.FindActionMap(actionMapName).FindAction(pThrow);
        interactAction = playerControls.FindActionMap(actionMapName).FindAction(pInteract);
        RegisterInputActions();
    }

    void RegisterInputActions()
    {
        moveAction.performed += context => moveInput = context.ReadValue<Vector2>(); //reads the value at the time of the input
        moveAction.canceled += context => moveInput = Vector2.zero; //when no player input, defaults to 0
    }
    private void onEnable()
    {
        moveAction.Enable();
        hideAction.Enable();
        throwAction.Enable();
        lookAction.Enable();
        interactAction.Enable();
    }

    private void onDisable()
    {
        moveAction.Disable();
        hideAction.Disable();
        throwAction.Disable();
        lookAction.Disable();
        interactAction.Disable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

    }

    // Update is called once per frame
    void FixUpdate()
    {
        rb.velocity = new Vector2(moveInput.x * moveSpeed, moveInput.y * moveSpeed);
    }
}

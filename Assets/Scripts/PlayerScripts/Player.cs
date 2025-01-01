using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
//using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using static InventorySystem;
using UnityEngine.EventSystems;
using static QuickSlotManager;
using static InputManager;
using static UniversalLevelManager;
using static InventoryManager;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.Rendering;


public class Player : MonoBehaviour
{
    public static Player mainPlayer;
    //[Header("Input Action Asset")]
    [SerializeField] public PlayerInput playerControls;


    [Header("Action Map Name References")]
    [SerializeField] private string actionMapName = "Gameplay";

    [Header("Action Name References")]
    [SerializeField] private string pMove = "Move";
    [SerializeField] private string pHide = "Hide";
    [SerializeField] private string pAim = "Aim";
    [SerializeField] private string pLook = "Look";
    [SerializeField] private string pInteract = "Interact";
    [SerializeField] private string pRun = "Run";
    [SerializeField] private string pPhone = "Phone";
    [SerializeField] private string pInventory = "Inventory";
    [SerializeField] private string pThrow = "Throw";

    [SerializeField] private LayerMask itemMask;
    [SerializeField] private LayerMask doorMask;

    private InputAction moveAction;
    private InputAction hideAction;
    private InputAction interactAction;
    private InputAction lookAction;
    private InputAction aimAction;
    private InputAction runAction;
    private InputAction phoneAction;
    private InputAction inventoryAction;
    private InputAction throwAction;

    private InputAction toggleMouseAction;


    //Variables for the action that change when the button is pressed
    public Vector2 moveInput { get; private set; }
    public Vector2 lookInput { get; private set; }


    Rigidbody rb;
    Animator anim;
    SpriteRenderer spriteRenderer;
    CapsuleCollider pcCollider; //in order to change the detection radius of the player when they are crouched
    SoundEmitter soundEmitter; //emits sounds for when players walk

    public bool isRunning { get; private set; }
    public bool isThrowing { get; private set; }
    public bool isInteracting { get; private set; }
    public bool isHidden { get; private set; }
    public bool phoneActive;
    public bool inventoryActive;
    public GameObject players1;
    public string characterDialogue;
    public GameObject DialogueBox;


    public int idleDir;

    public int moveSpeed = 5;
    public int defaultSound = 3;

    //list of cameras
    public GameObject[] cameras;
    public Transform throwSpawnPoint;
    public GameObject back;

    //this is the child object of the player that holds the flashlight
    public GameObject phoneFlashlight;

    //finds the index of the equipped item 
    public InventoryItemData equipedItemNum;
    public InventoryItemData phoneRef;

    public AudioSource walkingAudioSource; // The audio source for walking/running sounds
    public float walkingSpeedThreshold = 0.1f; // Threshold to determine if player is moving

    public float rotateSpeed = 3000f;

    private Vector3 previousPosition;

    public DialogueBox dialogue; 
 
    void Awake()
    {
        //reassigning the static mainplayer 
        //if(this != mainPlayer)
        //{
        //    mainPlayer = this;
        //    cameras[0] = FindObjectOfType<Camera>().gameObject;
        //    UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        //    playerControls = new PlayerInput();

        //    RegisterInputActions();
        //}

        mainPlayer = this;
        cameras[0] = FindObjectOfType<Camera>().gameObject;
        UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        playerControls = new PlayerInput();

        RegisterInputActions();

        //cameras[0] = FindObjectOfType<Camera>().gameObject;
        //UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        //moveAction = playerControls.FindActionMap(actionMapName).FindAction(pMove);
        //hideAction = playerControls.FindActionMap(actionMapName).FindAction(pHide);
        //lookAction = playerControls.FindActionMap(actionMapName).FindAction(pLook);
        //aimAction = playerControls.FindActionMap(actionMapName).FindAction(pAim);
        //interactAction = playerControls.FindActionMap(actionMapName).FindAction(pInteract);
        //runAction = playerControls.FindActionMap(actionMapName).FindAction(pRun);
        //phoneAction = playerControls.FindActionMap("UI").FindAction(pPhone);
        //inventoryAction = playerControls.FindActionMap("UI").FindAction(pInventory);
        //throwAction = playerControls.FindActionMap(actionMapName).FindAction(pThrow);

        //RegisterInputActions();
    }

    void registerInputs()
    {
        moveAction = playerControls.Gameplay.Move;
        runAction = playerControls.Gameplay.Run;
        hideAction = playerControls.Gameplay.Hide;
        lookAction = playerControls.Gameplay.Look;
        aimAction = playerControls.Gameplay.Aim;
        throwAction = playerControls.Gameplay.Throw;    
        interactAction = playerControls.Gameplay.Interact;
        phoneAction = playerControls.Gameplay.Phone;
        inventoryAction = playerControls.Gameplay.Inventory;
        toggleMouseAction = playerControls.Gameplay.ToggleMouse;
    }
    void RegisterInputActions()
    {
        registerInputs();
        moveAction.performed += context => moveInput = context.ReadValue<Vector2>(); //reads the value at the time of the input
        moveAction.canceled += context => moveInput = Vector2.zero; //when no player input, defaults to 0

        runAction.performed += context => toggleRun();
        //runAction.canceled += context => isRunning = false;

        hideAction.performed += context => toggleHide();
        //hideAction.canceled += context => playerNotHidden();

        lookAction.performed += context => lookInput = context.ReadValue<Vector2>();
        lookAction.performed += context => playerLook(lookInput);
        lookAction.canceled += context => lookInput = Vector2.zero;

        aimAction.performed += context => playerAim();
        aimAction.canceled += context => stopAiming();

        throwAction.performed += context => OnThrow();

        interactAction.performed += context => playerInteract();
        interactAction.canceled += context => isInteracting = false;

        phoneAction.performed += context => openPhone();

        inventoryAction.performed += context => openInventory();

        toggleMouseAction.performed += context => toggleMouse();
    }

    //public void UnregisterActions()
    //{
    //    moveAction.performed -= context => moveInput = context.ReadValue<Vector2>(); //reads the value at the time of the input
    //    moveAction.canceled -= context => moveInput = Vector2.zero; //when no player input, defaults to 0

    //    runAction.performed -= context => toggleRun();
    //    //runAction.canceled -= context => isRunning = false;

    //    hideAction.performed -= context => toggleHide();
    //    //hideAction.canceled -= context => playerNotHidden();

    //    lookAction.performed -= context => lookInput = context.ReadValue<Vector2>();
    //    lookAction.performed -= context => playerLook(lookInput);
    //    lookAction.canceled -= context => lookInput = Vector2.zero;

    //    aimAction.performed -= context => playerAim();
    //    aimAction.canceled -= context => stopAiming();

    //    throwAction.performed -= context => OnThrow();

    //    interactAction.performed -= context => playerInteract();
    //    interactAction.canceled -= context => isInteracting = false;

    //    phoneAction.performed -= context => openPhone();

    //    inventoryAction.performed -= context => openInventory();
    //}


    private void onEnable()
    {

        moveAction.Enable();
        hideAction.Enable();
        aimAction.Enable();
        lookAction.Enable();
        interactAction.Enable();
        phoneAction.Enable();
        inventoryAction.Enable();
        throwAction.Enable();
        toggleMouseAction.Enable();
    }

    private void onDisable()
    {

        moveAction.Disable();
        hideAction.Disable();
        aimAction.Disable();
        lookAction.Disable();
        interactAction.Disable();
        phoneAction.Disable();
        inventoryAction.Disable();
        throwAction.Disable();
        toggleMouseAction.Disable();

    }

    public void resetPlayerInputs()
    {
        RegisterInputActions();
    }

    void Start()
    {

        //playerControls = new PlayerInput();
        playerControls.Disable();
        playerControls.Enable();

        players1 = GameObject.FindWithTag("Player");
        rb = GetComponent<Rigidbody>();
        anim = this.GetComponentInChildren<Animator>();
        spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
        pcCollider = this.GetComponentInChildren<CapsuleCollider>();
        soundEmitter = this.GetComponentInChildren<SoundEmitter>();

        //inputManager.GetComponent<PlayerInput>().actions.FindActionMap("UI").Enable();

        if (walkingAudioSource == null)
        {
            Debug.LogError("Walking audio source is not assigned in PlayerInput script.");
        }

        // Initialize the previous position
        previousPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (players1 == null)
        {
            players1 = GameObject.FindWithTag("Player");
        }

        if (inventoryActive == false )
        {
            if (players1 != null && players1.activeInHierarchy)
            {
                playerMove();

                // Check if the player is walking
                if (moveInput != Vector2.zero)
                {
                    anim.SetBool("isWalking", true);
                    soundEmitter.soundLevel = isRunning ? 7 : defaultSound;

                    // Calculate the movement speed
                    Vector3 currentPosition = transform.position;
                    float movementSpeed = Vector3.Distance(currentPosition, previousPosition) / Time.deltaTime;

                    // Check if the player is moving
                    if (movementSpeed > walkingSpeedThreshold)
                    {
                        // If the audio is not playing, play it
                        if (!walkingAudioSource.isPlaying)
                        {
                            walkingAudioSource.Play();
                        }
                    }
                    else
                    {
                        // If the audio is playing but the player is not moving, stop it
                        if (walkingAudioSource.isPlaying)
                        {
                            walkingAudioSource.Stop();
                        }
                    }

                    // Update the previous position for the next frame
                    previousPosition = currentPosition;
                }
                else
                {
                    anim.SetBool("isWalking", false);
                    soundEmitter.soundLevel = 0;
                }
            }

        }
        if (players1 != null && players1.activeInHierarchy)
        {
            Vector3 atAngle = this.transform.forward;
            Quaternion spreadAngle = Quaternion.AngleAxis(50, new Vector3(1, 0, 0));
            Vector3 dir = spreadAngle * atAngle;
            Debug.DrawRay(this.transform.position, dir, Color.red);

            playerLook(lookInput);
        }
        if (isRunning)
        {
            if (players1 != null && players1.activeInHierarchy)
            {
                moveSpeed = 7 * (int)levelInstance.universalSpeed;
                soundEmitter.soundLevel = 7;
                soundEmitter.EmitSound();
            }
        }
        else
        {
            if (players1 != null && players1.activeInHierarchy)
            {
                moveSpeed = 3 * (int)levelInstance.universalSpeed;
                soundEmitter.soundLevel = defaultSound;
            }
        }


        if (isHidden)
        {
            if (players1 != null && players1.activeInHierarchy)
            {
                anim.SetBool("isHiding", true);
            }
        }
        else if (!isHidden)
        {
            if (players1 != null && players1.activeInHierarchy)
            {
                anim.SetBool("isHiding", false);
            }
        }

        //whenever the player switches direction that they are facing, they will also switch the camera position behind the players back to match that orientation
        switch (idleDir)
        {
              
            case 1:
                {
                    back.transform.localPosition = new Vector3(1.23f, 0.59f, -2.98f);
                    //throwSpawnPoint.transform.localPosition = new Vector3(1.23f, 0.59f, -0.08f);
                    break;
                }
            case -1:
                {
                    back.transform.localPosition = new Vector3(-1.23f, 0.59f, -2.98f);
                    //throwSpawnPoint.transform.localPosition = new Vector3(-1.23f, 0.59f, -0.08f);
                    break;
                }
            }
        }
     

    private void OnDestroy()
    {
    }

    //movement script
    public void playerMove()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            Vector3 direction = new Vector3(moveInput.x, 0, moveInput.y);
            Vector3 moveVector = transform.TransformDirection(direction) * moveSpeed;
            rb.velocity = new Vector3(moveVector.x, rb.velocity.y, moveVector.z);
            anim.SetFloat("moveY", moveInput.y);
            anim.SetFloat("moveSpeed", moveSpeed);
            if (moveInput.x != 0)
            {
                idleDir = (int)moveInput.x;
                anim.SetFloat("moveX", idleDir);
            }

            anim.SetBool("isWalking", true);

            //flip the flashlight around
            if(moveInput.y == -1)
            {
                phoneFlashlight.GetComponent<Flashlight>().light.gameObject.transform.localPosition = new Vector3(0, -0.511f, -0.19f);
                phoneFlashlight.GetComponent<Flashlight>().light.gameObject.transform.localRotation = Quaternion.Euler(11.804f, 180, 0);
            }
            else
            {
                phoneFlashlight.GetComponent<Flashlight>().light.gameObject.transform.localPosition = new Vector3(0, -0.511f, 0.19f);
                phoneFlashlight.GetComponent<Flashlight>().light.gameObject.transform.localRotation = Quaternion.Euler(11.804f, 0, 0);
            }

        }
    }


    public void DisableControls()
    {
        // Disable the input actions so that the player cannot control the character
        moveAction.Disable();
        hideAction.Disable();
        aimAction.Disable();
        lookAction.Disable();
        interactAction.Disable();
        runAction.Disable();
        phoneAction.Disable();
        inventoryAction.Disable();
        throwAction.Disable();
    }


    public void EnableControls()
    {
        // Re-enable the input actions to allow player control
        moveAction.Enable();
        hideAction.Enable();
        aimAction.Enable();
        lookAction.Enable();
        interactAction.Enable();
        runAction.Enable();
        phoneAction.Enable();
        inventoryAction.Enable();
        throwAction.Enable();
    }

    public void toggleRun()
    {
        if (players1 != null && players1.activeInHierarchy && isHidden != true)
        {
            if (isRunning)
            {
                isRunning = false;
            }
            else
            {
                isRunning = true;
            }
        }
    }

    //togging hiding with this method
    public void toggleHide()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            if (isHidden)
            {
                playerNotHidden();
            }
            else
            {
                playerHide();
            }
        }
    }
    public void playerHide()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            isHidden = true;
            //add code to make players smaller with smaller collider 
            pcCollider.height = 1.9f;
            pcCollider.center = new Vector3(0, -1.4f, 0.07253164f);

            anim.SetTrigger("CrouchTrigger");
        }
    }

    public void playerNotHidden()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            isHidden = false;
            //code to make player colliders go back to original size 
            pcCollider.height = 3.521872f;
            pcCollider.center = new Vector3(0, -0.6789588f, 0.07253164f);
        }
    }


    public void playerLook(Vector2 directionIn)
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            
            if (directionIn.x > 0)
            {
                //transform.Rotate(-Vector3.up * rotateSpeed);
                //transform.Rotate(-Vector3.up * rotateSpeed);
                transform.Rotate(new Vector3(Input.GetAxis("Mouse X") * 0, -1, 0) * rotateSpeed*2);
            }
            else if (directionIn.x < 0)
            {
                //transform.Rotate(Vector3.up * rotateSpeed);
                //transform.Rotate(Vector3.up * rotateSpeed);
                transform.Rotate(new Vector3(Input.GetAxis("Mouse X") * 0, 1, 0) * rotateSpeed*2);
            }

            //rotating the back which will rotate camera up or down 
            if(isThrowing)
            {
                back.transform.Rotate(new Vector3(Input.GetAxis("Mouse Y")*-1, 0, 0) * rotateSpeed);
                phoneFlashlight.transform.Rotate(new Vector3(Input.GetAxis("Mouse Y") * -1, 0, 0)  * rotateSpeed*5);
            }
            else
            {
                back.transform.localRotation = Quaternion.Euler(new Vector3(0, 0, 0));
                phoneFlashlight.transform.localRotation = Quaternion.Euler(new Vector3(9.1f, 0, 0));
            }
        }
    }



    public void playerAim()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            //entire sequence is a test on how exactly an item will be called and then executed for its function
            isThrowing = true;
            cameras[0].GetComponent<CameraFollow>().aimMode = true;

            if (current.inventory.Count != 0 && equipedItemNum != phoneRef)
            {
                //Vector3 spawnPosition = new Vector3(this.transform.position.x, this.transform.position.y + 2.5f, this.transform.position.z);
                //Quaternion spawnRotation = Quaternion.Euler(this.transform.rotation.x, this.transform.rotation.y, this.transform.rotation.z);
                ////computing direction to throw
                //Vector3 throwingDirection = Camera.main.transform.position - this.transform.position;
                //throwingDirection = Quaternion.Euler(0, -90, 0) * throwingDirection;

                ////instantiates items above players and then throws it
                //GameObject tempObj = Instantiate(current.Get(equipedItemNum).data.prefab, spawnPosition, spawnRotation); 
                //ExecuteEvents.Execute<IUseEvent>(tempObj, null, (x, y) => x.Throw(idleDir, throwingDirection));
                //current.Remove(current.inventory[0].data);  
            }
        }
        
    }

    public void stopAiming()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            isThrowing = false;
            cameras[0].GetComponent<CameraFollow>().aimMode = false;
        }
    }

    public void OnThrow()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            Debug.Log("Throw button is working correctly");
            
            if (equipedItemNum != null && current.hasItem(equipedItemNum) == true && equipedItemNum != phoneRef && isThrowing)
            {
                Debug.Log("Thrown item is equipped.");
                Vector3 spawnPosition = throwSpawnPoint.position;
                //new Vector3(this.transform.position.x+1f, this.transform.position.y + 1.5f, this.transform.position.z);
                Quaternion spawnRotation = Quaternion.Euler(throwSpawnPoint.rotation.x, throwSpawnPoint.rotation.y, throwSpawnPoint.rotation.z);
                //Quaternion.Euler(cameras[0].transform.rotation.x, cameras[0].transform.rotation.y, cameras[0].transform.rotation.z);
                //computing direction to throw
                Vector3 throwingDirection = throwSpawnPoint.forward;
                //throwingDirection = Quaternion.Euler(0, 0, 0) * throwingDirection;

                //instantiates items above players and then throws it
                GameObject tempObj = Instantiate(current.Get(equipedItemNum).data.prefab, spawnPosition, spawnRotation);
                ExecuteEvents.Execute<IUseEvent>(tempObj, null, (x, y) => x.Throw(idleDir, throwingDirection));
            }
        }
    }

    public void playerInteract()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            Vector3 atAngle = this.transform.forward;
            Quaternion spreadAngle = Quaternion.AngleAxis(50, new Vector3(1, 0, 0));
            Vector3 dir = spreadAngle * atAngle;
            Debug.DrawRay(this.transform.position, dir, Color.red);
            Vector3 halfExtents = new Vector3(1, 1, (transform.position).magnitude);
            RaycastHit[] hitObjects = Physics.BoxCastAll(transform.position, halfExtents, dir, spreadAngle, 0.5f, itemMask);
            for (int i = 0; i < hitObjects.Length; i++)
            {
                ExecuteEvents.Execute<InteractInterface>(hitObjects[i].transform.gameObject, null, (x, y) => x.Interact(this.gameObject));
                //hitObjects[i].transform.GetComponent<ItemObject>().OnHandlePickupItem();
                //Debug.Log(current.inventory.Count);
            }

            //checks specifically for doors, but also items that are interactable that have dialogue
            RaycastHit[] doorObjects = Physics.BoxCastAll(transform.position, halfExtents, dir, spreadAngle, 0.7f, doorMask);
            for (int i = 0; i < doorObjects.Length; i++)
            {
                ExecuteEvents.Execute<InteractInterface>(doorObjects[i].transform.gameObject, null, (x, y) => x.Interact(this.gameObject));

                //Vector3 destination = doorObjects[i].transform.GetComponent<TeleportScript>().destination;
                //this.gameObject.transform.position = destination;
                //Debug.Log("Teleporting player to " + destination.ToString());

            }
        }
    }

    public void UseItem(InventoryItemData item)
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            if (current.inventory.Count > 0)
            {
                Vector3 spawnPosition = new Vector3(this.transform.position.x + 2f, -1000, this.transform.position.z);
                Quaternion spawnRotation = Quaternion.Euler(this.transform.rotation.x, this.transform.rotation.y, this.transform.rotation.z);
                GameObject tempObj = Instantiate(current.Get(item).data.prefab, spawnPosition, spawnRotation);
                ExecuteEvents.Execute<IUseEvent>(tempObj, null, (x, y) => x.Use());
            }
        }
        
    }

    //instantiates a phone object somewhere and then shows the canvas tied to that phone object
    public void openPhone()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            GameObject tempObj;
            if (current.inventory.Count != 0 && phoneActive == false && current.Get(phoneRef) != null)
            {
                //find phone item in inventory then instantiate
                //Vector3 spawnPosition = new Vector3(this.transform.position.x + 2f, -1000, this.transform.position.z);
                //Quaternion spawnRotation = Quaternion.Euler(this.transform.rotation.x, this.transform.rotation.y, this.transform.rotation.z);
                //tempObj = Instantiate(current.Get(phoneRef).data.prefab, spawnPosition, spawnRotation);
                phoneFlashlight.SetActive(true);
                //ExecuteEvents.Execute<IUseEvent>(phoneFlashlight, null, (x, y) => x.Use());
                phoneActive = true;
                //inputManager.GetComponent<PlayerInput>().actions.FindActionMap(actionMapName).Disable();
                //UnityEngine.Cursor.lockState = CursorLockMode.None;
            }
            else if (current.Get(phoneRef) != null) //only activates if you have a phone so that errors do no occur when players do not have one but try to access the feature
            {
                //tempObj = FindObjectOfType<PlayerPhone>().GameObject();
                //tempObj.GetComponent<PlayerPhone>().ExitPhone();
                phoneActive = false;
                phoneFlashlight.SetActive(false);
                //inputManager.GetComponent<PlayerInput>().actions.FindActionMap(actionMapName).Enable();
            }
        }
        
        
        
    }

    public void closePhone()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            phoneActive = false;
            //inputManager.GetComponent<PlayerInput>().actions.FindActionMap(actionMapName).Enable();
            playerControls.Gameplay.Enable();

            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        }
    }

    //method to opening up an inventory UI which may be attached to the player
    public void openInventory()
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            if (inventoryActive == false)
            {
                inventoryManagerInstance.openInventoryObj.SetActive(true);
                inventoryActive = true;
                //inputManager.GetComponent<PlayerInput>().actions.FindActionMap(actionMapName).Disable();
                playerControls.Gameplay.Disable();
                UnityEngine.Cursor.lockState = CursorLockMode.None;

            }
            else
            {
                inventoryManagerInstance.openInventoryObj.SetActive(false);
                inventoryActive = false;
                //inputManager.GetComponent<PlayerInput>().actions.FindActionMap(actionMapName).Enable();
                playerControls.Gameplay.Enable();
                UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            }

            //inputManager.playerManager.SwitchCurrentActionMap(actionMapName);
        }
    }

    IEnumerator transitionCrouch(float time)
    {
        if (players1 != null && players1.activeInHierarchy)
        {
            anim.SetTrigger("CrouchTrigger");

            yield return new WaitForSeconds(time);
        }
    }
    public string JuneDialogue(string dialogueInput)
    {
        DialogueBox.SetActive(true);
        dialogueInput = characterDialogue;
        return dialogueInput;
    }

    public void toggleMouse()
    {
        if(UnityEngine.Cursor.lockState == CursorLockMode.Locked)
        {
            UnityEngine.Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
        }
    }
}

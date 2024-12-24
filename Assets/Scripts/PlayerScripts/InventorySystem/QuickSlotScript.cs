using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static InventorySystem;
using TMPro;
using UnityEngine.InputSystem;
using static InputManager;
using UnityEngine.EventSystems;
//using static UnityEditor.Progress;



public class QuickSlotScript : MonoBehaviour
{

    [SerializeField]
    private Image m_icon; //the icon for the item


    [SerializeField]
    private GameObject m_stackObj;//how many player owns

    [SerializeField]
    private TextMeshProUGUI m_stackLabel; //shows the label of how many

    

    public InventoryItem itemOriginal;
    public int slotNum; //to change for the different slots

    public void Start()
    {
        //inputManager.GetComponent<PlayerInput>().actions.FindActionMap("QuickslotMap").Enable();
    }



    public void Set(InventoryItem item)
    {
        m_icon.sprite = item.data.icon;
        itemOriginal = item; //so it can be used in another method


        m_stackLabel.text = item.stackSize.ToString(); //shows the amount the player owns of that item
    }

    //calls upon the useItem method within the item prefabs which while making sure the user has stacks of the item
    public void usingButtonAction()
    {
        if(itemOriginal.stackSize>=1)
        {
            
            Vector3 spawnPosition = new Vector3(this.transform.position.x + 2f, -1000, this.transform.position.z);
            Quaternion spawnRotation = Quaternion.Euler(this.transform.rotation.x, this.transform.rotation.y, this.transform.rotation.z);
            GameObject tempObj = Instantiate(itemOriginal.data.prefab, spawnPosition, spawnRotation);
            ExecuteEvents.Execute<IUseEvent>(tempObj, null, (x, y) => x.Use());

            Set(itemOriginal);
        }

    }

    //sets the input actions to each key and allow them to call upon the useItem method
    public void Update()
    {
        
        if (slotNum == 0 && m_stackLabel.text != "0")
        {
            inputManager.GetComponent<PlayerInput>().QuickslotMap.UseTwo.performed += ctx => usingButtonAction();
        }
        else if (slotNum == 1 && m_stackLabel.text != "0")
        {
            inputManager.GetComponent<PlayerInput>().QuickslotMap.UseThree.performed += ctx => usingButtonAction();
        }
        else if (slotNum == 2 && m_stackLabel.text != "0")
        {
            inputManager.GetComponent<PlayerInput>().QuickslotMap.UseFour.performed += ctx => usingButtonAction();
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static InventorySystem;
using TMPro;
using UnityEngine.InputSystem;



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

    

    
    public void Set(InventoryItem item)
    {
        m_icon.sprite = item.data.icon;
        itemOriginal = item; //so it can be used in another method

        //if(item.stackSize <= 1)
        //{
        //    m_stackObj.SetActive(false); //when items don't exist then there won't be an icon for it
        //    return;
        //}

        m_stackLabel.text = item.stackSize.ToString(); //shows the amount the player owns of that item
    }

    //calls upon the useItem method within the item prefabs which while making sure the user has stacks of the item
    public void usingButtonAction()
    {
        if(itemOriginal.stackSize>=1)
        {
            GameObject ob = itemOriginal.data.prefab;

            Set(itemOriginal);
        }

    }

    //sets the input actions to each key and allow them to call upon the useItem method
    public void Update()
    {
       
    }
}

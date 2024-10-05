using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static InventorySystem;
using static QuickSlotScript;
using static QuickSlotManager;
//using static UnityEditor.Progress;
using UnityEngine.EventSystems;

public class SlotField : MonoBehaviour
{
    [SerializeField]
    private Image m_icon; //the icon for the item

    [SerializeField]
    private TextMeshProUGUI m_label; //the name of item

    [SerializeField]
    private GameObject m_stackObj;//how many player owns

    [SerializeField]
    private TextMeshProUGUI m_stackLabel; //shows the label of how many

    public Toggle button;
    

    public InventoryItem itemOriginal;

    //for the quick item slots
    public void Set(InventoryItem item)
    {
        m_icon.sprite = item.data.icon;
        m_label.text = item.data.itemName;
        itemOriginal = item; //so it can be used in another method

        //if(item.stackSize <= 1)
        //{
        //    m_stackObj.SetActive(false); //when items don't exist then there won't be an icon for it
        //    return;
        //}

        
        m_stackLabel.text = item.stackSize.ToString(); //shows the amount the player owns of that item
    }
    

    public void setQuickSlotTwo()
    {
        QuickManager.slotPositions[0].gameObject.GetComponent<QuickSlotScript>().Set(itemOriginal);
    }

    public void setQuickSlotThree()
    {
        QuickManager.slotPositions[1].gameObject.GetComponent<QuickSlotScript>().Set(itemOriginal);
    }

    public void setQuickSlotFour()
    {
        QuickManager.slotPositions[2].gameObject.GetComponent<QuickSlotScript>().Set(itemOriginal);
    }
    public void usingButtonAction()
    {
        GameObject ob = itemOriginal.data.prefab;
        
    }

    public void UseItemFromInventory()
    {
        Vector3 spawnPosition = new Vector3(this.transform.position.x + 2f, -1000, this.transform.position.z);
        Quaternion spawnRotation = Quaternion.Euler(this.transform.rotation.x, this.transform.rotation.y, this.transform.rotation.z);
        GameObject tempObj = Instantiate(itemOriginal.data.prefab, spawnPosition, spawnRotation);
        ExecuteEvents.Execute<IUseEvent>(tempObj, null, (x, y) => x.Use());
    }

    public void pickButton(Button b)
    {
        b.Select();
    }
}

using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static InventorySystem;
using UnityEngine.InputSystem;


public class ThrowingItemSlot : MonoBehaviour
{
    [SerializeField]
    private Image m_icon; //the icon for the item


    [SerializeField]
    private GameObject m_stackObj;//how many player owns




    public InventoryItem itemOriginal;
    public Player player;
    public int slotNum; //to change for the different slots

    public void Start()
    {
       player = FindAnyObjectByType<Player>();
    }



    public void Set(InventoryItem item)
    {
        m_icon.sprite = item.data.icon;
        itemOriginal = item; //so it can be used in another method


    }
    // Update is called once per frame
    void FixedUpdate()
    {
        if(player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        }
        if(player.equipedItemNum != null && current.hasItem(player.equipedItemNum))
        {
            Set(current.Get(player.equipedItemNum));
        }
    }
}

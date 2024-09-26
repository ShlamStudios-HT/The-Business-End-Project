using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectItemOnOpen : MonoBehaviour
{
    public InventoryManager inventoryManager;

    //script is needed to select an item when the menu first opens

    private void OnEnable()
    {
        inventoryManager.firstSelectedItem();
    }

    
}

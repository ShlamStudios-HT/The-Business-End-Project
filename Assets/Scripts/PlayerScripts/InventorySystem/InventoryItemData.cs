using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="Inventory Item Data")]
public class InventoryItemData : ScriptableObject
{
    //attribute of an item
    public string itemName;
    public string itemID;
    public Sprite icon;
    public GameObject prefab;

    public string itemDescript;
}

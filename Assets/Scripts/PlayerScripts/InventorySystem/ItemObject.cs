using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemObject : MonoBehaviour, InteractInterface
{
    public InventoryItemData referenceItem; //makes the item reference that can be placed inside the inventory dictionary 
    public DialogueBox DialogueBox;
    public void OnHandlePickupItem()
    {
        InventorySystem.current.Add(referenceItem);
        Debug.Log(InventorySystem.current.Get(referenceItem).data + InventorySystem.current.Get(referenceItem).stackSize.ToString());
        //destroys the item in the game world
        
        Destroy(this.gameObject);
    }

    public void Interact(GameObject player)
    {
        OnHandlePickupItem();
        //feeds in description string 
        //player.GetComponent<Player>().dialogue.feedString(refernceItem.descript);
    }
    private void Update()
    {
        
    }


}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class InventorySystem : MonoBehaviour
{
    public static InventorySystem current;
    public Dictionary<InventoryItemData, InventoryItem> m_itemDictionary; //using a dictionary to sort an inventory (sorts using key values)

    [SerializeField] public UnityEvent onInventoryChangedEvent; //calling the event change to update the UI of inventory in the Inventory Manager

    [SerializeField]
    public List<InventoryItem> inventory { get; private set; }

    //keeping track of how many items the player currently has 
    int currentInventorySpace = 0;
    int inventoryMaxSize = 50;
    private void Start()
    {
        
        current = this;
        inventory = new List<InventoryItem>();
        m_itemDictionary = new Dictionary<InventoryItemData, InventoryItem>();
        

    }

    public class InventoryItem
    {
        [SerializeField]
        public InventoryItemData data { get; private set; }
        public int stackSize { get; private set; } //size of the stack of that item

        public InventoryItem(InventoryItemData source)
        {
            data = source;
            AddToStack();
        }

        public void AddToStack()
        {
            current.onInventoryChangedEvent.Invoke();
            stackSize++; //adding to the stack size, increases the amount of that specific item
        }

        public void RemoveFromStack()
        {
            current.onInventoryChangedEvent.Invoke();
            stackSize--; //decreasing the stack size which decreases the amount of that item in inventory
        }
    }
    //gets the item using the key value
    public InventoryItem Get(InventoryItemData referenceData)
    {
        if(m_itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            return value;
        }
        return null;
    }

    //checks if the user has the item in inventory
    public bool hasItem(InventoryItemData referenceData) {
        if (m_itemDictionary.ContainsKey(referenceData))
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    //adds the item to the inventory system itself, aka the List
    public void Add(InventoryItemData referenceData)
    {
        if (m_itemDictionary.TryGetValue(referenceData, out InventoryItem value))
        {
            value.AddToStack();
            current.onInventoryChangedEvent.Invoke();
        }
        else if (currentInventorySpace <= inventoryMaxSize)
        {
            InventoryItem newItem = new InventoryItem(referenceData);
            inventory.Add(newItem);
            m_itemDictionary.Add(referenceData, newItem);
            current.onInventoryChangedEvent.Invoke();
            currentInventorySpace++;
        }
        else
        {
            Debug.Log("Inventory Full");
        }
    }

    //removes items from the inventory
    public void Remove(InventoryItemData referenceData)
    {
        if(m_itemDictionary.TryGetValue(referenceData, out InventoryItem value)) //finds the item by key value
        {
            value.RemoveFromStack(); //removes from stack first

            if(value.stackSize == 0) //if there is none left of that item then removes from list completely
            {
                inventory.Remove(value);
                m_itemDictionary.Remove(referenceData);
                currentInventorySpace--;
            }
            current.onInventoryChangedEvent.Invoke();
        }
    }
   
}

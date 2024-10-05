using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static InventorySystem;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager inventoryManagerInstance;

    public GameObject slotPrefab;
    public List<GameObject> slotPositions;
    public GameObject parentOpenInventory;
    int positionNum = 0;


    public Toggle firstSelect;
    public GameObject openInventoryObj;

    // Start is called before the first frame update
    void Start()
    {
        //InventorySystem.current.onInventoryChangedEvent += OnUpdateInventory;
    }

    private void Awake()
    {
        if(inventoryManagerInstance != null)
        {
            Destroy(this);
        }
        else
        {
            DontDestroyOnLoad(this.gameObject);
            inventoryManagerInstance = this;
        }

        firstSelectedItem();
    }


    public void OnUpdateInventory()
    {
        foreach(Transform t in parentOpenInventory.transform)
        {
            Debug.Log("This is the transform for item: " +t.gameObject.ToString());
            if(t.GetComponent<SlotField>() != null)
            {
                Destroy(t.gameObject);
            }
        }
        DrawInventory();
        positionNum = 0;
    }

    public void DrawInventory()
    {
        
        foreach(InventoryItem item in InventorySystem.current.inventory)
        {
            
            AddInventorySlot(item);
        }
    }

    public void AddInventorySlot(InventoryItem item)
    {
        GameObject obj = Instantiate(slotPrefab);
        obj.transform.SetParent(parentOpenInventory.transform, false);

        SlotField slot = obj.GetComponent<SlotField>();
        slot.transform.position = slotPositions[positionNum].transform.position;
        positionNum++;
        slot.Set(item);

        firstSelect = slot.button;

    }

    public void firstSelectedItem()
    {
        if (firstSelect != null) {
            firstSelect.Select();
        }
    }
    // Update is called once per frame
    void Update()
    { 
    }
}

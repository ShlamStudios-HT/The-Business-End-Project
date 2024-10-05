using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static InventorySystem;

public class QuickSlotManager : MonoBehaviour
{
    public int slotNum;
    public List<GameObject> slotPositions;

    QuickSlotScript quickSlotUse;
    static public QuickSlotManager QuickManager;

    // Start is called before the first frame update
    void Awake()
    {
        if (QuickManager == null) {
            QuickManager = this;
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

}

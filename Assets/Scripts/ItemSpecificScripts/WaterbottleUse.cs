using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterbottleUse : MonoBehaviour, IUseEvent
{
    public void Use()
    {
        Debug.Log("Waterbottle used!");
    }

    public void Throw()
    {
        Debug.Log("Waterbottle thrown!");
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public interface InteractInterface : IEventSystemHandler
{
    //interface to place on anything interactable, such as items, doors, etc.
    void Interact(GameObject player);
}

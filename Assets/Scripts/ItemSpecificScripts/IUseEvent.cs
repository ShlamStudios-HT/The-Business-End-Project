using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

//gives all items a use function 
public interface IUseEvent : IEventSystemHandler
{
    void Use();

    void Throw(int throwDir, Vector3 playerPos);
}

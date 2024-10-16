using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField] bool freezeZAxis = true;
    public Camera activeCamera;
    //handles all flat sprites in order to keep them looking at the camera constantly

    // Update is called once per frame
    private void LateUpdate()
    {
        activeCamera = FindAnyObjectByType<Camera>();   
        if(freezeZAxis)
        {
            transform.rotation = Quaternion.Euler(0f, activeCamera.transform.rotation.eulerAngles.y, 0f);
        }
        else
        {
            transform.rotation = activeCamera.transform.rotation;
        }
    }
}

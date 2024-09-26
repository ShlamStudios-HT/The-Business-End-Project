using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorMap : MonoBehaviour
{
    [SerializeField] public List<Lights> lightMap = new List<Lights>();
    [SerializeField] public List<Intercom> intercomMap = new List<Intercom>();

    public Canvas mapCanvas;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    //toggle for the opening of the map
    public void openLightMap()
    {
        if(mapCanvas.enabled == false)
        {
            mapCanvas.enabled = true;
        }
        else
        {
            mapCanvas.enabled = false;
        }
    }

    //place onto buttons within the canvas light map then assign room number in order to specify which light it is toggling
    public void toggleLight(int roomNum)
    {
        lightMap[roomNum].toggleRoomLights();
    }
}

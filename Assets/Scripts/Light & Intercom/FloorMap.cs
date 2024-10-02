using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FloorMap : MonoBehaviour
{
    [SerializeField] public List<Lights> lightMap = new List<Lights>();
    [SerializeField] public List<Intercom> intercomMap = new List<Intercom>();

    public Canvas mapCanvas;
    public Toggle firstSelect;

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
            firstSelect.Select();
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

    public void useIntercom(int n)
    {
        intercomMap[n].playIntercomSound();
    }
}

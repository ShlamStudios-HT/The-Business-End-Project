using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assertions.Comparers;

public class UniversalLevelManager : MonoBehaviour
{
    //Universal Level Manager tracks what floors players are on and assigns the correct maps for phone interface to it
    public static UniversalLevelManager levelInstance;

    //each floor has its own maps which hold the lights and the intercoms, this allows the phone manager to use it to access what is going on
    [SerializeField] public List<FloorMap> floorMaps;
    //list of levels that start with a cutscene 
    [SerializeField] public List<int> floorsWithCutscene;

    //keeps track of what floor the player is on in order to use correct maps
    public int currentLevel;

    //change this in order to slow down the entire game to a standstill as a pseudo pause button
    public float universalSpeed = 1;

    public bool inCutscene;

    // Start is called before the first frame update
    void Start()
    {
        if(levelInstance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            levelInstance = this;
        }

        FloorMap thisFloorMap = FindAnyObjectByType(typeof(FloorMap)) as FloorMap;
        floorMaps.Add(thisFloorMap);
        currentLevel = 0;

        if (floorsWithCutscene.Contains(currentLevel)) {
            inCutscene = true;
        }
    }


    public void pauseGame()
    {
        if(universalSpeed != 0)
        {
            universalSpeed = 0;
        }
        else
        {
            universalSpeed = 1;
        }
    }

    public void openMap()
    {
        floorMaps[currentLevel].openLightMap();
    }

    public void closeMap()
    {
        floorMaps[currentLevel].mapCanvas.enabled = false;
    }
}

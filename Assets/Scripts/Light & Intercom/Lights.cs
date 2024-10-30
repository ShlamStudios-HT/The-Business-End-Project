using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class Lights : MonoBehaviour
{
    public GameObject lightbulb;
    public Toggle toggle;
    public float lightTimer = 5f;

    bool lightOn;

    public enum LightType { PermanentLight, Flickering };
    [SerializeField] public LightType lightType;
    
    private void Awake()
    {
        
        if(lightbulb.active == true)
        {
            lightOn = true;
        }
        else
        {
            lightOn = false;
        }
        if(toggle != null)
        {
            toggle.isOn = lightOn;
        }

    }

    private void Update()
    {
        switch (lightType)
        {   
            case LightType.PermanentLight:
                {
                    lightbulb.SetActive(true);
                    break;
                }
            case LightType.Flickering:
                {
                    if (lightOn)
                    {
                        lightbulb.SetActive(true);
                        StartCoroutine(lightFlickerTimer());

                    }
                    else
                    {
                        lightbulb.SetActive(false);
                    }
                    break;
                }
        }

        //if (lightOn)
        //{
        //    lightbulb.SetActive(true);
        //    StartCoroutine(lightFlickerTimer());

        //}
        //else
        //{
        //    lightbulb.SetActive(false);
        //}
    }

        //toggles a specific light on or off depending on what is happening with it
        public void toggleRoomLights()
    {
        if (lightOn)
        {
          lightOn = !lightOn;
        }
        else if(lightOn == false)
        {
            lightOn = true;

        }
    }

    void lightFlicker()
    {
        if(lightOn)
        {
            lightbulb.SetActive(true);
            
            lightOn = false;
            lightbulb.SetActive(false);
            toggle.isOn = lightOn;
        }
    }

    IEnumerator lightFlickerTimer()
    {
        yield return new WaitForSeconds(lightTimer);
        if(toggle != null)
        {
            toggle.isOn = false;
        }

        yield break;
    }
}



using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    public Light light;
    public Light pointLight;
    public bool drainOverTime;
    public float maxBrightness = 1;
    public float minBrightness = 0.1f;
    public float drainRate = 5;


    // Start is called before the first frame update
    void Start()
    {
        light = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        //limits how much can be drained and drains the intensity until it becomes small enough to turn off
        Mathf.Clamp(light.intensity, minBrightness, maxBrightness);
        if (drainOverTime && light.enabled == true)
        {
            if(light.intensity > minBrightness)
            {
                light.intensity -= Time.deltaTime * (drainRate/1000);
            }
        }

        //turns the lights on and off
        if(light.intensity <= minBrightness)
        {
            light.gameObject.SetActive(false);
            pointLight.gameObject.SetActive(false);
        }
        else
        {
            light.gameObject.SetActive(true);
            pointLight.gameObject.SetActive(true);
        }
    }

    public void rechargeLight(float amount)
    {
        light.intensity += amount;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flashlight : MonoBehaviour
{
    public Light light;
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
        Mathf.Clamp(light.intensity, minBrightness, maxBrightness);
        if (drainOverTime && light.enabled == true)
        {
            if(light.intensity > minBrightness)
            {
                light.intensity -= Time.deltaTime * (drainRate/1000);
            }
        }

        if(light.intensity <= minBrightness)
        {
            this.gameObject.SetActive(false);
        }
    }

    public void rechargeLight()
    {
        light.intensity += 1;
    }
}

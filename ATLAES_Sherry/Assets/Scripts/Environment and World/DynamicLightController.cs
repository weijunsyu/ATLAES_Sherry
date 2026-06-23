using UnityEngine;
using UnityEngine.Experimental.Rendering.Universal;
using UnityEngine.Rendering.Universal;

public class DynamicLightController : MonoBehaviour
{
    [SerializeField] private UserData userData = null;

    private Light2D[] dynamicLightsList;

    private bool lightOn;

    private void Awake()
    {
        dynamicLightsList = GetComponentsInChildren<Light2D>();
    }

    private void Start()
    {
        ToggleLights();
        lightOn = userData.GetDynamicLights();
    }
    private void Update()
    {
        UpdateLights(); // convert to delegate / event
    }

    private void UpdateLights()
    {
        bool dynamicLights = userData.GetDynamicLights();
        if (dynamicLights != lightOn)
        {
            ToggleLights();
            lightOn = dynamicLights;
        }
    }
    private void ToggleLights()
    {
        if (userData.GetDynamicLights())
        {
            foreach (Light2D light in dynamicLightsList)
            {
                light.enabled = true;
            }
        }
        else
        {
            foreach (Light2D light in dynamicLightsList)
            {
                if (light.lightType == Light2D.LightType.Global)
                {
                    light.enabled = true;
                    light.intensity = 1;
                    light.lightOrder = -100;
                }
                else
                {
                    light.enabled = false;
                }
            }

        }
    }
}

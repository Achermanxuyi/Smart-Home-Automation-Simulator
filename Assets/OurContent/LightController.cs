using UnityEngine;

public class LightContoller : ConnectionComputer
{
    public Light controlledLight;
    public float flickerAmount = 0f;
    public bool startsOn = true;

    private float intensity;
    private float originalIntensity;

    public void Start()
    {
        originalIntensity = controlledLight.intensity;
        if (startsOn)
        {
            intensity = 1f;
        }
        else
        {
            intensity = 0f;
            controlledLight.intensity = 0f;
        }
    }

    public override void Accept(Value value, int depth, InputConnector from)
    {
        intensity = ValueToFloat(value);
    }

    public void Update()
    {
        controlledLight.intensity = originalIntensity * intensity * (1f + Random.Range(-flickerAmount, flickerAmount));
    }
}

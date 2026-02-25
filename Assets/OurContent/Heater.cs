

using UnityEngine;
using UnityEngine.UI;

public class Heater : ConnectionComputer
{
    private static readonly float MAX_TEMPERATURE = 40f;
    private static readonly float MIN_TEMPERATURE = 0f;
    private static readonly float DISPERSION_RATE = 0.00005f;

    public static float temperature = 20f;
    public static bool hasDispersed = false;

    public OutputConnector output;
    public Slider thermometer;
    public float heatingRate = 0.0001f;

    private bool on = false;

    public override void Accept(Value value, int depth, InputConnector from)
    {
        on = ValueToFloat(value) > 0.5f;
    }

    public void Update()
    {
        hasDispersed = false;
        if (on)
        {
            temperature = Mathf.Lerp(MAX_TEMPERATURE, temperature, Mathf.Exp(-Time.deltaTime * heatingRate * Clock.speed));
        }
        output.Accept(new Value()
        {
            type = ValueType.Temperature,
            numberValue = temperature,
        }, 0, null);
        thermometer.value = temperature;
    }

    public void LateUpdate()
    {
        if (!hasDispersed)
        {
            hasDispersed = true;
            temperature = Mathf.Lerp(GetAvgTemp(), temperature, Mathf.Exp(-Time.deltaTime * DISPERSION_RATE * Clock.speed));
        }
    }

    public float GetAvgTemp()
    {
        return (Mathf.Sin(Time.time * 0.1f) * 0.1f + 1f) * MAX_TEMPERATURE * 0.5f + MIN_TEMPERATURE;
    }
}
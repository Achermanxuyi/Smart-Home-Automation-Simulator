

using UnityEngine;

public class ConnectionComputerCooldownPeriod : ConnectionComputer
{

    public float cooldownLength = 5f;
    public ConnectionComputer computer;

    private float cooldownTime = 0f;
    private Value lastValue;

    public override void Accept(Value value, int depth, InputConnector from)
    {
        if (value.type == lastValue.type && value.numberValue == lastValue.numberValue)
        {
            computer.Accept(value, depth + 1, from);
        }
        else if (cooldownTime <= 0f)
        {
            computer.Accept(value, depth + 1, from);
            cooldownTime = cooldownLength;
            lastValue = value;
        }
    }

    public void Update()
    {
        if (cooldownTime > 0f)
        {
            cooldownTime -= Time.deltaTime * Clock.speed;
        }
    }
}
using UnityEngine;

public class Switch : ConnectionNode
{
    public OutputConnector output;

    private bool state = false;
    public void Toggle()
    {
        state = !state;
    }

    public void Update()
    {
        output.Accept(new Value()
        {
            type = ValueType.Bool,
            numberValue = state ? 1.0f : 0.0f
        }, 0, null);
    }
}

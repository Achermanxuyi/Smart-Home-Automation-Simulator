

using UnityEngine;

public class ObjectSwapper : ConnectionComputer
{
    public GameObject onObject;
    public GameObject offObject;
    public override void Accept(Value value, int depth, InputConnector from)
    {
        bool on = ValueToFloat(value) > 0.5f;
        onObject.SetActive(on);
        offObject.SetActive(!on);
    }
}
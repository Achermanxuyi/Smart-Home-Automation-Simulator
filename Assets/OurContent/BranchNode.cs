using UnityEngine;

public class BranchNode : ConnectionComputer
{

    public OutputConnector trueOutput;
    public OutputConnector falseOutput;

    public InputConnector conditionInput;
    public InputConnector branchingInput;

    public float min = 1.5f;
    public float max = 5f;

    private bool currentState = false;
    public override void Accept(Value value, int depth, InputConnector from)
    {
        if (from == conditionInput)
        {
            currentState = Condition(value);
        }
        else if (from == branchingInput)
        {
            if (currentState)
            {
                trueOutput.Accept(value, depth + 1, null);
            }
            else
            {
                falseOutput.Accept(value, depth + 1, null);
            }
        }
    }

    public bool Condition(Value value)
    {
        if (value.type == ValueType.Number)
        {
            float v = value.numberValue;
            return ((v < min) || (v > max));
        }
        return false;
    }
}

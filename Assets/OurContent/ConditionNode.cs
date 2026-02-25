using TMPro;
using UnityEngine;

public class ConditionNode : ConnectionComputer
{

    public OutputConnector output;
    public GameObject hiddenUI;
    public GameObject hiddenInput;

    public TextMeshProUGUI minText;
    public TextMeshProUGUI maxText;
    public TextMeshProUGUI currentText;

    public float min = 1.5f;
    public float max = 5f;
    public bool inside = true;

    private ValueType lastType = ValueType.None;
    public override void Accept(Value value, int depth, InputConnector from)
    {
        if (value.type != lastType)
        {
            lastType = value.type;
            SetMin(min);
            SetMax(max);
        }
        currentText.text = ValueToString(value);
        Value result = new()
        {
            type = ValueType.Bool,
            numberValue = Condition(value) ? 1.0f : 0.0f
        };
        output.Accept(result, depth + 1, null);
    }

    public bool Condition(Value value)
    {
        float v = ValueToFloat(value);
        return inside ^ ((v < min) || (v > max));
    }

    public void SetMin(float value)
    {
        min = value;
        minText.text = ValueToString(FloatToValue(value, lastType));
    }

    public void SetMax(float value)
    {
        max = value;
        maxText.text = ValueToString(FloatToValue(value, lastType));
    }

    public override void HideStuff()
    {
        hiddenUI.SetActive(false);
        output.gameObject.SetActive(false);
        hiddenInput.SetActive(false);
    }

    public override void ShowStuff()
    {
        hiddenUI.SetActive(true);
        output.gameObject.SetActive(true);
        hiddenInput.SetActive(true);
    }
}

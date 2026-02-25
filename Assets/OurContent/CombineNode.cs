using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class CombineNode : ConnectionComputer
{
    public OutputConnector output;
    public InputConnector first;
    public InputConnector second;
    public TextMeshProUGUI text;
    public GameObject canvas;

    public bool orMode = true;

    public Value[] v = new Value[2];
    public override void Accept(Value value, int depth, InputConnector from)
    {
        if (from == first)
        {
            v[0] = value;
        }
        else
        {
            v[1] = value;
        }
    }

    public void Start()
    {
        UpdateText();
    }

    public void ToggleType()
    {
        orMode = !orMode;
        UpdateText();
    }

    public void Update()
    {
        output.Accept(new Value()
        {
            numberValue = Condition() ? 1f : 0f,
            type = ValueType.Bool
        }, 0, null);
    }

    public void GrabButton(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRRayInteractor)
        {
            ToggleType();
        }
    }

    public void UpdateText()
    {
        if (orMode)
        {
            text.text = "OR";
        }
        else
        {
            text.text = "AND";
        }
    }

    public bool Condition()
    {
        if (orMode)
        {
            return ValueToFloat(v[0]) > 0.5f || ValueToFloat(v[1]) > 0.5f;
        }
        else
        {
            return ValueToFloat(v[0]) > 0.5f && ValueToFloat(v[1]) > 0.5f;
        }
    }

    public override void HideStuff()
    {
        output.gameObject.SetActive(false);
        first.gameObject.SetActive(false);
        second.gameObject.SetActive(false);
        canvas.SetActive(false);
    }
    public override void ShowStuff()
    {
        output.gameObject.SetActive(true);
        first.gameObject.SetActive(true);
        second.gameObject.SetActive(true);
        canvas.SetActive(true);
    }
}

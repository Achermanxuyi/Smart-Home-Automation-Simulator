using UnityEngine;

public class Wire : MonoBehaviour, IConnectionAcceptor
{
    public float velocityWeight = 3.0f;
    public int samples = 30;

    private LineRenderer line;
    private ConnectionNode.Value heldValue = new ConnectionNode.Value() {
        type = ConnectionNode.ValueType.None
    };

    public static float NumberToBrightness(float value)
    {
        return 0.9f - 0.8f / (Mathf.Exp(value) + 1);
    }

    public static Vector3 GetValueColour(ConnectionNode.Value value)
    {
        if (value.type == ConnectionNode.ValueType.Number)
        {
            float brightness = NumberToBrightness(value.numberValue);
            return new Vector3(0x00, 0x63, 0xff) * brightness / 0xff;
        }
        if (value.type == ConnectionNode.ValueType.Bool)
        {
            if (value.numberValue > 0.5f)
            {
                return new Vector3(0x22, 0xff, 0x22) / 0xff;
            }
            else
            {
                return new Vector3(0xff, 0x22, 0x22) / 0xff;
            }
        }
        if (value.type == ConnectionNode.ValueType.Time)
        {
            float brightness = NumberToBrightness(value.numberValue);
            return new Vector3(0xff, 0xff, 0x44) * brightness / 0xff;
        }
        if (value.type == ConnectionNode.ValueType.Temperature)
        {
            float brightness = NumberToBrightness(value.numberValue);
            return new Vector3(0xff, 0x55, 0x00) * brightness / 0xff;
        }
        return new Vector3(0.5f, 0.5f, 0.5f);
    }

    public void Start()
    {
        line = GetComponent<LineRenderer>();
    }

    public void Accept(ConnectionNode.Value value, int depth, InputConnector from)
    {
        heldValue = value;
    }

    public void Update()
    {
        Vector3 colour = GetValueColour(heldValue);
        Vector3 darker = colour * 0.5f;
        line.colorGradient = new Gradient()
        {
            colorKeys = new GradientColorKey[]
            {
                new(new Color(darker.x, darker.y, darker.z, 1), 0f),
                new(new Color(colour.x, colour.y, colour.z, 1), 1f)
            }
        };
        heldValue.type = ConnectionNode.ValueType.None;
    } 
    public void SetShape(Vector3 startPos, Vector3 startDir, Vector3 endDir, Vector3 endPos)
    {
        Vector3[] positions = new Vector3[samples];
        for (int i = 0; i < samples; i++)
        {
            positions[i] = ComputePoint(startPos, startDir, endDir, endPos, i / (samples - 1.0f));
        }
        line.positionCount = samples;
        line.SetPositions(positions);
    }

    public Vector3 ComputePoint(Vector3 startPos, Vector3 startDir, Vector3 endDir, Vector3 endPos, float t)
    {
        float tt = t * t;
        float nt = 1 - t;
        float ntt = nt * nt;
        return (ntt * nt * startPos) +
            (3 * ntt * t * (startPos + startDir * velocityWeight)) +
            (3 * nt * tt * (endPos + endDir * velocityWeight)) +
            (tt * t * endPos);
    }

    public void Hide()
    {
        line.positionCount = 0;
        line.SetPositions(new Vector3[0]);
    }
}

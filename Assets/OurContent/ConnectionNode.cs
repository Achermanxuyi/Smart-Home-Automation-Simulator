
using System;
using UnityEngine;

public abstract class ConnectionNode : MonoBehaviour
{
    public enum ValueType
    {
        None = 0, Number, Time, Temperature, Bool
    }
    public struct Value
    {
        public ValueType type;
        public float numberValue;
    }

    public string ValueToString(Value value)
    {
        if (value.type == ValueType.Number)
        {
            return value.numberValue.ToString("F2");
        }
        else if (value.type == ValueType.Time)
        {
            if (value.numberValue > 0.999f)
            {
                return "24:00";
            }
            return new DateTime(2000, 1, 1, Mathf.FloorToInt(value.numberValue * 24) % 24, Mathf.FloorToInt(value.numberValue * 24 % 1 * 60), 0).ToString("HH:mm");
        }
        else if (value.type == ValueType.Temperature)
        {
            return value.numberValue.ToString("F1") + "°C";
        }
        else if (value.type == ValueType.Bool)
        {
            return value.numberValue > 0.5 ? "Yes" : "No";
        }
        return "?";
    }

    public float ValueToFloat(Value value)
    {
        if (value.type == ValueType.Number)
        {
            return value.numberValue;
        }
        else if (value.type == ValueType.Time)
        {
            return value.numberValue;
        }
        else if (value.type == ValueType.Temperature)
        {
            return value.numberValue / 40.0f;
        }
        else if (value.type == ValueType.Bool)
        {
            return value.numberValue;
        }
        return 0.0f;
    }

    public Value FloatToValue(float numberValue, ValueType type)
    {
        Value value;
        value.type = type;
        value.numberValue = 0;
        if (value.type == ValueType.Number)
        {
            value.numberValue = numberValue;
        }
        else if (value.type == ValueType.Time)
        {
            value.numberValue = numberValue;
        }
        else if (value.type == ValueType.Temperature)
        {
            value.numberValue = numberValue * 40.0f;
        }
        else if (value.type == ValueType.Bool)
        {
            value.numberValue = numberValue;
        }
        return value;
    }
}

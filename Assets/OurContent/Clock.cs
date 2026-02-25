using UnityEngine;

public class Clock : ConnectionNode
{
    public static float speed = 1f;
    public static float MAX_SPEED = 60 * 60 * 24 / 3f;

    public OutputConnector output;

    public Transform hourHand;
    public Transform minuteHand;
    public Transform secondHand;

    public VRSlider slider;

    public float value = 0.0f;

    private Quaternion hourHandDefault;
    private Quaternion minuteHandDefault;
    private Quaternion secondHandDefault;

    public void Start()
    {
        hourHandDefault = hourHand.localRotation;
        minuteHandDefault = minuteHand.localRotation;
        secondHandDefault = secondHand.localRotation;
    }
    public void Update()
    {
        value += Time.deltaTime * speed / (60 * 60 * 24);
        value %= 1.0f;
        UpdateHands();
        output.Accept(new Value
        {
            type = ValueType.Time,
            numberValue = value
        }, 0, null);
    }

    public void UpdateHands()
    {
        hourHand.localRotation = hourHandDefault * Quaternion.AngleAxis(360 * 2 * value, Vector3.up);
        minuteHand.localRotation = minuteHandDefault * Quaternion.AngleAxis(360 * 2 * 12 * value, Vector3.up);
        secondHand.localRotation = secondHandDefault * Quaternion.AngleAxis(360 * 2 * 12 * 60 * value, Vector3.up);
    }

    public void UpdateSpeed(float value)
    {
        speed = Mathf.Lerp(1f, MAX_SPEED, Mathf.Pow(value, 3));
    }
}

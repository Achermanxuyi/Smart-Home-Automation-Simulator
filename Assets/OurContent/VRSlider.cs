using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.Events;

public class VRSlider : MonoBehaviour
{
    public GameObject sliderBall;
    public GameObject sliderBar;
    public float min = 0.0f;
    public float max = 1.0f;
    public float value = 0.5f;

    public float sliderLength = 1.0f;

    public UnityEvent<float> sliderUpdated = new();

    private GameObject currentHolder;

    public void Start()
    {
        // don't send event
        SetSliderPosition(value, false);
        sliderBar.transform.localScale = new Vector3(sliderBar.transform.localScale.x, sliderLength / 2f, sliderBar.transform.localScale.z);
    }

    public void Update()
    {
        if (currentHolder != null)
        {
            Vector3 offset = transform.position - currentHolder.transform.position;
            
            Vector3 rayHit = currentHolder.transform.position + currentHolder.transform.forward / Vector3.Dot(currentHolder.transform.forward, transform.forward) * Vector3.Dot(transform.forward, offset);
            float attemptedValue = Vector3.Dot(rayHit - transform.position, transform.right) / sliderLength + 0.5f;
            SetSliderPosition(attemptedValue);
        }
    }

    public void SetSliderPosition(float to, bool invoke = true)
    {
        value = Mathf.Clamp(to, min, max);
        sliderBall.transform.localPosition = new Vector3((Mathf.InverseLerp(min, max, value) - 0.5f) * sliderLength, 0, 0);
        if (invoke)
        {
            sliderUpdated.Invoke(value);
        }
    }

    public void Grab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRRayInteractor)
        {
            currentHolder = args.interactorObject.transform.gameObject;
        }
    }

    public void Release(SelectExitEventArgs args)
    {
        if (args.interactorObject.transform.gameObject == currentHolder)
        {
            currentHolder = null;
        }
    }
}

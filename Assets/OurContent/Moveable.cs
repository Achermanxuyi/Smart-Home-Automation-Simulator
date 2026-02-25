

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Moveable : MonoBehaviour
{

    public GameObject objectToMove;
    public bool preserveXRotation = true;
    public bool preserveYRotation = false;
    public bool preserveZRotation = true;
    public UnityEvent onGrab;

    private Transform originalParent;
    private Vector3 originalRotation;
    private bool moving = false;

    public void Awake()
    {
        onGrab ??= new();
    }

    public void Grab(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRRayInteractor)
        {
            onGrab.Invoke();
            originalParent = objectToMove.transform.parent;
            originalRotation = objectToMove.transform.rotation.eulerAngles;
            objectToMove.transform.SetParent(args.interactorObject.transform, true);
            moving = true;
        }
    }

    public void Release(SelectExitEventArgs args)
    {
        if (args.interactorObject is XRRayInteractor)
        {
            objectToMove.transform.SetParent(originalParent, true);
            moving = false;
        }
    }

    public void Update()
    {
        if (moving)
        {
            objectToMove.transform.rotation = Quaternion.Euler(
                preserveXRotation ? originalRotation.x : objectToMove.transform.rotation.eulerAngles.x,
                preserveYRotation ? originalRotation.y : objectToMove.transform.rotation.eulerAngles.y,
                preserveZRotation ? originalRotation.z : objectToMove.transform.rotation.eulerAngles.z
            );
        }
    }
}
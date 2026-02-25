using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class Connection : MonoBehaviour
{
    public enum State
    {
        Initial, Held, Connected, Disconnected
    }
    public OutputConnector source;
    public InputConnector target;
    public float removeDelay = 10f;

    public State state = State.Initial;
    private float removeTimer = 0f;
    public void ConnectTo(InputConnector connector)
    {
        connector.SetInput(source);
        target = connector;
        state = State.Connected;
    }

    public void PickedUp(SelectEnterEventArgs args)
    {
        if (args.interactorObject is XRRayInteractor)
        {
            if (state == State.Initial)
            {
                source.CreateConnection();
                GetComponent<XRGrabInteractable>().interactionLayers = InteractionLayerMask.GetMask("HeldConnections");
                state = State.Held;
            }
            else if (state == State.Connected)
            {
                target.SetInput(null);
                state = State.Held;
            }
        }
    }

    public void LetGo()
    {
        if (state == State.Held)
        {
            state = State.Disconnected;
        }
    }

    public void Update()
    {
        if (state == State.Disconnected)
        {
            if (removeTimer < removeDelay)
            {
                removeTimer += Time.deltaTime;
                return;
            }
            Destroy(gameObject);
        }
        else
        {
            removeTimer = 0;
        }
    }
}

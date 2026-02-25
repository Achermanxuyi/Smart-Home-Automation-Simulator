using UnityEngine;
using UnityEngine.Windows;
using UnityEngine.XR.Interaction.Toolkit;

public class InputConnector : MonoBehaviour, IConnectionAcceptor
{
    public Wire wire;
    public MeshRenderer socketRenderer;

    public OutputConnector source;

    public ConnectionComputer computer;

    public void SetInput(OutputConnector input)
    {
        if (source != null)
        {
            source.RemoveOutput(this);
        }
        source = input;
        if (source != null)
        {
            socketRenderer.enabled = false;
            input.AddOutput(this);
            wire.SetShape(
                input.transform.position,
                input.transform.forward,
                transform.forward,
                transform.position
            );
        }
        else
        {
            socketRenderer.enabled = true;
            wire.Hide();
        }
    }

    public void Update()
    {

        if (source == null)
        {
            wire.Hide();
        }
        else
        {
            wire.SetShape(
                source.transform.position,
                source.transform.forward,
                transform.forward,
                transform.position
            );
        }
    }

    public void Accept(ConnectionNode.Value value, int depth, InputConnector from)
    {
        if (depth > 100) // likely infinite loop and this is the easiest fix
        {
            return;
        }
        if (source == null)
        {
            return;
        }
        wire.Accept(value, depth + 1, this);
        computer.Accept(value, depth + 1, this);
    }

    public void Connected(SelectEnterEventArgs args)
    {
        if (args.interactableObject.transform.TryGetComponent(out Connection conn))
        {
            conn.ConnectTo(this);
        }
    }
}

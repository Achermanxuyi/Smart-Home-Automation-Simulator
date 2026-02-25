using System.Collections.Generic;
using UnityEngine;

public class OutputConnector : MonoBehaviour, IConnectionAcceptor
{

    public GameObject connectionPrefab;
    public List<InputConnector> outputs = new();

    private Connection dangler;

    public void Start()
    {
        CreateConnection();
    }

    public Connection CreateConnection()
    {
        Connection grabbed = dangler;
        dangler = Instantiate(connectionPrefab).GetComponent<Connection>();
        dangler.source = this;
        dangler.transform.SetParent(transform);
        dangler.transform.localPosition = Vector3.zero;
        return grabbed;
    }

    public void Accept(ConnectionNode.Value value, int depth, InputConnector from)
    {
        foreach (InputConnector o in outputs)
        {
            o.Accept(value, depth + 1, null);
        }
    }

    public void AddOutput(InputConnector conn)
    {
        outputs.Add(conn);
    }

    public void RemoveOutput(InputConnector conn)
    {
        outputs.Remove(conn);
    }
}

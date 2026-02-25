using UnityEngine;

public class NodeSpawner : MonoBehaviour
{
    public GameObject nodePrefab;
    public Transform trackingTo;

    public Vector3 offset;
    //private float initialRotation;

    public void Start()
    {
        SpawnNode();
        //initialOffset = transform.position - trackingTo.position;
        //initialRotation = transform.rotation.eulerAngles.y - transform.rotation.eulerAngles.y;
    }

    public void Update()
    {
        transform.position = offset + trackingTo.position;
        transform.position = new Vector3(
            transform.position.x, 0.5f, transform.position.z
        );
        //transform.rotation = Quaternion.Euler(
        //    transform.rotation.eulerAngles.x,
        //    initialRotation + trackingTo.rotation.eulerAngles.y,
        //    transform.rotation.eulerAngles.z
        //);
    }

    public GameObject SpawnNode()
    {
        GameObject go = Instantiate(nodePrefab);
        go.transform.SetParent(transform);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;
        ConnectionComputer cc = go.GetComponent<ConnectionComputer>();
        cc.HideStuff();
        Moveable m = go.GetComponentInChildren<Moveable>();
        if (m == null)
        {
            Debug.LogError("Spawned node does not have a Moveable component in its children.");
            return go;
        }
        m.onGrab ??= new();
        m.onGrab.AddListener(() => {
            m.onGrab.RemoveAllListeners();
            cc.ShowStuff();
            SpawnNode();
            
            go.transform.SetParent(transform.parent.parent.parent.parent, true);
        });
        return go;
    }
}

using UnityEngine;
using UnityEngine.UI;

public class NodeManager : MonoBehaviour
{
    [Header("Node Reference")]
    public GameObject nodeToDelete;

    [Header("Delete Button")]
    public Button deleteButton;
    
    [Header("UI Canvas")]
    public Canvas canvas;

    void Start()
    {
        // Auto-assign the main camera to the canvas
        if (canvas != null)
        {
            canvas.worldCamera = Camera.main;
            Debug.Log("Canvas camera assigned to: " + Camera.main.name);
        }
        else
        {
            Debug.LogError("Canvas is not assigned in NodeManager!");
        }
        
        // Add button listener
        if (deleteButton != null)
        {
            deleteButton.onClick.AddListener(DeleteTheNode);
        }
        else
        {
            Debug.LogError("Delete Button is not assigned in NodeManager!");
        }
    }
    
    public void DeleteTheNode()
    {
        if (nodeToDelete != null)
        {
            Debug.Log("Attempting to delete: " + nodeToDelete.name);
            Destroy(nodeToDelete);
        }
        else
        {
            Debug.LogError("NodeToDelete is NULL! Please assign it in the Inspector.");
        }
    }

    void OnDestroy()
    {
        if (deleteButton != null)
        {
            deleteButton.onClick.RemoveListener(DeleteTheNode);
        }
    }
}
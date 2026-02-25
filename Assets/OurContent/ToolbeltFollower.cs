using UnityEngine;

public class ToolbeltFollower : MonoBehaviour
{
    [Header("References")]
    public Transform head;
    
    [Header("Position Settings")]
    [Range(-1f, 0f)]
    public float heightOffset = -0.4f;   // Below camera (waist level)
    
    [Range(0f, 1f)]
    public float forwardOffset = 0.3f;   // Distance in front
    
    [Header("Optional: Side Offset")]
    [Range(-0.5f, 0.5f)]
    public float sideOffset = 0f;        // Left/right adjustment
    
    [Header("Debug")]
    public bool showDebugGizmo = true;

    void Start()
    {
        if (head == null)
        {
            head = Camera.main.transform;
            Debug.Log($"Toolbelt auto-assigned head: {head.name}");
        }
        
        if (head == null)
        {
            Debug.LogError("ToolbeltFollower: No head/camera found!");
        }
    }

    void LateUpdate()
    {
        if (head == null) return;

        // Get forward direction, flattened to horizontal plane
        Vector3 forward = head.forward;
        forward.y = 0;
        
        // Safety check for when looking straight up/down
        if (forward.magnitude < 0.01f)
        {
            forward = head.transform.parent != null ? 
                      head.transform.parent.forward : Vector3.forward;
            forward.y = 0;
        }
        
        forward.Normalize();

        // Calculate right direction for side offset
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;

        // Position the toolbelt
        Vector3 targetPosition = head.position 
            + forward * forwardOffset           // Forward
            + Vector3.up * heightOffset         // Height
            + right * sideOffset;               // Side

        transform.position = targetPosition;

        // Make it face the user (rotate towards camera)
        Vector3 lookDirection = head.position - transform.position;
        lookDirection.y = 0;
        
        if (lookDirection.magnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(lookDirection.normalized);
        }
    }

    void OnDrawGizmos()
    {
        if (!showDebugGizmo || head == null) return;

        // Draw line from head to toolbelt
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(head.position, transform.position);
        
        // Draw toolbelt position
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.1f);
        
        // Draw forward direction
        Gizmos.color = Color.red;
        Vector3 forward = head.forward;
        forward.y = 0;
        forward.Normalize();
        Gizmos.DrawRay(head.position, forward * forwardOffset);
    }
}
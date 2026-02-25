using UnityEngine;

public class UIFaceUser : MonoBehaviour
{
    [Header("Target Canvas")]
    public Canvas canvas;

    [Header("Facing Settings")]
    public bool faceUser = true;
    public float faceSmoothSpeed = 8f;

    private Transform cameraTransform;

    void Start()
    {
        // Get main camera reference
        if (Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        else
        {
            Debug.LogWarning("Main Camera not found. Please tag your XR camera as 'MainCamera'.");
        }

        // Ensure canvas assigned
        if (canvas == null)
        {
            Debug.LogWarning("Canvas is not assigned in UIFaceUser.");
        }
    }

    void Update()
    {
        if (!faceUser || canvas == null || cameraTransform == null) return;

        // Compute direction from camera to canvas
        Vector3 direction = cameraTransform.position - canvas.transform.position;

        // only rotates around Y
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(-direction);
            Quaternion currentRotation = canvas.transform.rotation;

            // toward the target
            Quaternion smoothedRotation = Quaternion.Slerp(
                currentRotation,
                targetRotation,
                Time.deltaTime * faceSmoothSpeed
            );

            Vector3 euler = smoothedRotation.eulerAngles;
            euler.x = currentRotation.eulerAngles.x;
            euler.z = currentRotation.eulerAngles.z;

            canvas.transform.rotation = Quaternion.Euler(euler);
        }
    }
}

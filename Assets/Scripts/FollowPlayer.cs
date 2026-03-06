using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public Transform player;
    public Vector3 backViewOffset = new Vector3(0, 5, -10);
    public Vector3 frontViewOffset = new Vector3(0, 3, 5);
    public float smoothSpeed = 0.250f; // Slightly faster for smoother follow (adjust as needed)
    public float moveSpeed = 5f; // Manual camera movement speed
    
    private bool isFrontView = false;
    private float moveX = 0f; // Horizontal manual movement (left/right)
    private float moveY = 0f; // Vertical manual movement (up/down)

    void LateUpdate()
    {
        // Reset manual movement to 0 each frame (only apply when keys are held)
        moveX = 0f;
        moveY = 0f;

        // Toggle between front and back view
        if (Input.GetKeyDown(KeyCode.E))
            isFrontView = !isFrontView;
        
        // Choose the current view offset
        Vector3 currentOffset = isFrontView ? frontViewOffset : backViewOffset;
        Vector3 desiredPosition = player.position + player.transform.TransformDirection(currentOffset);
        
        // Smooth follow movement
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;

        // Make the camera look at the player
        transform.LookAt(player);

        // Manual camera movement
        // ←
        if (Input.GetKey(KeyCode.Keypad4))
            moveX = 3f;
        // →
        else if (Input.GetKey(KeyCode.Keypad6))
            moveX = -3f;

        // ↑
        if (Input.GetKey(KeyCode.Keypad8))
            moveY = 3f;
        // ↓
        else if (Input.GetKey(KeyCode.Keypad2))
            moveY = -3f;
        
        // Apply manual translation in local space
        transform.Translate(new Vector3(moveX, moveY, 0f) * moveSpeed * Time.deltaTime);
    }
}

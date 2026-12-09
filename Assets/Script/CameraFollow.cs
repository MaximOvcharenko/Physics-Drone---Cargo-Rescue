using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    public Transform target; // The drone
    public Vector3 offset = new Vector3(0f, 6f, -14f);
    public float rotateSpeed = 90f; // Degrees per second for Q / E

    private float yawAngle = 0f;
    private float pitchAngle = 20f;

    void Start()
    {
        yawAngle = transform.eulerAngles.y;
        pitchAngle = transform.eulerAngles.x;
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Rotate camera horizontally around the drone with Q and E
        if (Keyboard.current != null)
        {
            if (Keyboard.current.qKey.isPressed)
            {
                yawAngle -= rotateSpeed * Time.deltaTime;
            }
            if (Keyboard.current.eKey.isPressed)
            {
                yawAngle += rotateSpeed * Time.deltaTime;
            }
        }

        // Keep constant distance from the drone and stay horizontal (do not tilt with the drone)
        Quaternion yawRotation = Quaternion.Euler(0f, yawAngle, 0f);
        transform.position = target.position + yawRotation * offset;
        transform.rotation = Quaternion.Euler(pitchAngle, yawAngle, 0f);
    }
}

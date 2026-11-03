using UnityEngine;
using UnityEngine.InputSystem; // Required for the new Input System

public class cameraFollow : MonoBehaviour
{
    //---------------------//
    public Transform target;
    public Vector3 offset = new Vector3(1, 1, -5);
    public float lookSensitivity = 1f;
    public float pitchMin = -20f;
    public float pitchMax = 60f;
    //---------------------//
    private float yaw;
    private float pitch;
    //---------------------//
    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }
    //---------------------/
    void LateUpdate()
    {
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue() * lookSensitivity;
            yaw += mouseDelta.x;
            pitch -= mouseDelta.y;
        }

        pitch = Mathf.Clamp(pitch, pitchMin, pitchMax);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.rotation = rotation;
        transform.position = desiredPosition;
    }
    //---------------------/
}
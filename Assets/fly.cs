using UnityEngine;
using UnityEngine.InputSystem;

public class fly : MonoBehaviour
{
    [Header("Flight Settings")]
    public float normalSpeed = 15f;
    public float diveSpeed = 35f;
    public float turnSpeed = 60f;
    public float pitchSpeed = 40f;

    void Update()
    {
        float pitch = 0f;
        float yaw = 0f;
        bool isDiving = false;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) pitch = 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) pitch = -1f;

            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) yaw = -1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) yaw = 1f;

            isDiving = Keyboard.current.leftShiftKey.isPressed;
        }

        float currentSpeed = isDiving ? diveSpeed : normalSpeed;

        transform.Rotate(Vector3.up, yaw * turnSpeed * Time.deltaTime);

        transform.Rotate(Vector3.right, pitch * pitchSpeed * Time.deltaTime);

        if (isDiving)
        {
            transform.Rotate(Vector3.right, pitchSpeed * 0.5f * Time.deltaTime);
        }

        transform.Translate(Vector3.forward * currentSpeed * Time.deltaTime);
    }
}

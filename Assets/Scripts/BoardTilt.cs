using UnityEngine;
using UnityEngine.InputSystem;

public class BoardTilt : MonoBehaviour
{
    public float maxTiltAngle = 20f;
    public float tiltSmoothSpeed = 6f;
    public Rigidbody ballRb;
    public float stickToFloorForce = 15f;

    private Quaternion currentTilt = Quaternion.identity;

    void FixedUpdate()
    {
        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveInput.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveInput.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveInput.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveInput.x -= 1f;
        }

        if (Gamepad.current != null && moveInput == Vector2.zero)
            moveInput = Gamepad.current.leftStick.ReadValue();

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        float targetX = moveInput.y * maxTiltAngle;
        float targetZ = -moveInput.x * maxTiltAngle;
        Quaternion targetRotation = Quaternion.Euler(targetX, 0f, targetZ);
        currentTilt = Quaternion.Slerp(currentTilt, targetRotation, tiltSmoothSpeed * Time.fixedDeltaTime);

        transform.rotation = currentTilt;

        // Press ball perpendicularly into the tilted floor so it never pops into the air
        if (ballRb != null)
        {
            ballRb.AddForce(-transform.up * stickToFloorForce, ForceMode.Acceleration);
        }
    }
}
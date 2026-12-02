using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(200)]
public class GunnerStabilization : MonoBehaviour
{
    [Header("Tank References")]
    public TankTurret tankTurret;

    [Header("Camera Settings")]
    public float horizontalSpeed = 90f;
    public float verticalSpeed = 30f;

    [Header("Virtual Joystick")]
    public float mouseSensitivity = 0.003f;
    public float deadzone = 0.02f;
    public float responseCurve = 3f;

    private Vector2 joystick;
    private float yaw;
    private float pitch;
    public Quaternion ViewRotation =>
    Quaternion.Euler(pitch, yaw, 0f);

    void OnEnable()
    {
        yaw = transform.eulerAngles.y;

        pitch = Mathf.DeltaAngle(
            0f, transform.eulerAngles.x);

        joystick = Vector2.zero;
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        joystick += Mouse.current.delta.ReadValue()
            * mouseSensitivity;

        joystick.x = Mathf.Clamp(joystick.x, -1f, 1f);
        joystick.y = Mathf.Clamp(joystick.y, -1f, 1f);

        if (Keyboard.current != null &&
            Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            joystick = Vector2.zero;
        }

        float horizontal = ApplyResponseCurve(joystick.x);
        float vertical = ApplyResponseCurve(joystick.y);

        yaw += horizontal * horizontalSpeed * Time.deltaTime;
        pitch -= vertical * verticalSpeed * Time.deltaTime;

        yaw = Mathf.Repeat(yaw, 360f);
        pitch = Mathf.Clamp(pitch, -80f, 80f);
    }

    void LateUpdate()
    {
        transform.rotation = Quaternion.Euler(
            pitch, yaw, 0f);
    }

    float ApplyResponseCurve(float input)
    {
        if (Mathf.Abs(input) <= deadzone)
            return 0f;

        float magnitude = Mathf.InverseLerp(
            deadzone, 1f, Mathf.Abs(input));

        return Mathf.Sign(input) *
            Mathf.Pow(magnitude, responseCurve);
    }
}
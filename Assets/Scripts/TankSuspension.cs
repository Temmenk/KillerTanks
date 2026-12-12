using UnityEngine;

public class TankSuspension : MonoBehaviour
{
    [Header("Road Wheels")]
    public Transform[] leftWheels;
    public Transform[] rightWheels;

    [Header("Suspension Settings")]
    public LayerMask groundLayer;
    public float wheelRadius = 0.35f;
    public float suspensionTravel = 0.25f;
    public float suspensionSpeed = 10f;

    private Vector3[] leftRestPositions;
    private Vector3[] rightRestPositions;

    void Start()
    {
        leftRestPositions = SavePositions(leftWheels);
        rightRestPositions = SavePositions(rightWheels);
    }

    void LateUpdate()
    {
        UpdateWheels(leftWheels, leftRestPositions);
        UpdateWheels(rightWheels, rightRestPositions);
    }

    Vector3[] SavePositions(Transform[] wheels)
    {
        Vector3[] positions = new Vector3[wheels.Length];

        for (int i = 0; i < wheels.Length; i++)
        {
            positions[i] = wheels[i].localPosition;
        }

        return positions;
    }

    void UpdateWheels(Transform[] wheels, Vector3[] restPositions)
    {
        for (int i = 0; i < wheels.Length; i++)
        {
            Transform wheel = wheels[i];

            Vector3 restWorldPosition =
                wheel.parent.TransformPoint(restPositions[i]);

            Vector3 origin = restWorldPosition + Vector3.up;

            Vector3 targetPosition = restPositions[i];

            if (Physics.Raycast(origin, Vector3.down,
                out RaycastHit hit, 3f, groundLayer))
            {
                Vector3 desiredPosition =
                    hit.point + Vector3.up * wheelRadius;

                Vector3 localPosition =
                    wheel.parent.InverseTransformPoint(
                        desiredPosition);

                targetPosition.y = Mathf.Clamp(
                    localPosition.y,
                    restPositions[i].y - suspensionTravel,
                    restPositions[i].y + suspensionTravel);
            }

            wheel.localPosition = Vector3.Lerp(
                wheel.localPosition,
                targetPosition,
                suspensionSpeed * Time.deltaTime);
        }
    }
}
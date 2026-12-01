using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GunnerRangefinder : MonoBehaviour
{
    public TMP_Text rangeIndicator;
    public LayerMask rangeLayers;
    public float measuredRange { get; private set; }
    public bool hasValidRange { get; private set; }

    private Camera gunnerCamera;

    void Start()
    {
        gunnerCamera = GetComponent<Camera>();
        rangeIndicator.text = "----";
    }

    void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            MeasureRange();
        }
    }

    void MeasureRange()
    {
        Ray ray = gunnerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(ray, out RaycastHit hit,
            Mathf.Infinity, rangeLayers,
            QueryTriggerInteraction.Ignore))
        {
            measuredRange = hit.distance;
            hasValidRange = true;

            rangeIndicator.text =
                Mathf.RoundToInt(measuredRange)
                .ToString("0000") + " M";
        }
        else
        {
            measuredRange = 0f;
            hasValidRange = false;

            rangeIndicator.text = "----";
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GunnerRangefinder : MonoBehaviour
{
    public TMP_Text rangeIndicator;
    public LayerMask rangeLayers;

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
            rangeIndicator.text =
                Mathf.RoundToInt(hit.distance)
                .ToString("0000") + " M";
        }
        else
        {
            rangeIndicator.text = "----";
        }
    }
}
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// Selecting the device with the ray raises DeviceSelected (PRD stage 3).
[RequireComponent(typeof(XRSimpleInteractable))]
public class DeviceSelectable : MonoBehaviour
{
    [SerializeField] string deviceId = "centrifuge";

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => TrainingEvents.RaiseDeviceSelected(deviceId));
    }
}

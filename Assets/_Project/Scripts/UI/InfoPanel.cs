using UnityEngine;
using UnityEngine.UI;

// Device info panel (PRD stage 3). Opens when the device is selected with the ray.
public class InfoPanel : MonoBehaviour
{
    [SerializeField] string deviceId = "centrifuge";
    [SerializeField] GameObject content;
    [SerializeField] Button closeButton;

    void Awake()
    {
        content.SetActive(false);
        closeButton.onClick.AddListener(() => content.SetActive(false));
    }

    void OnEnable() => TrainingEvents.DeviceSelected += OnDeviceSelected;
    void OnDisable() => TrainingEvents.DeviceSelected -= OnDeviceSelected;

    void OnDeviceSelected(string id)
    {
        if (id == deviceId) content.SetActive(true);
    }
}

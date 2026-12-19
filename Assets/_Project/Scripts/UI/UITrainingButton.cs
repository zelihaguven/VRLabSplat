using UnityEngine;
using UnityEngine.UI;

// A UI button (pressed with the trigger) that sends a training event:
// a device button press (power, start) or selecting the device for its info panel.
[RequireComponent(typeof(Button))]
public class UITrainingButton : MonoBehaviour
{
    enum Action { PressButton, SelectDevice }

    [SerializeField] Action action;
    [SerializeField] string id = "power";

    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() =>
        {
            if (action == Action.PressButton) TrainingEvents.RaiseButtonPressed(id);
            else TrainingEvents.RaiseDeviceSelected(id);
        });
    }
}

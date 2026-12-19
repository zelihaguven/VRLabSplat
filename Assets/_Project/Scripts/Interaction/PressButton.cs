using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

// A device button (power, start). Selecting it raises ButtonPressed (PRD stages 6 and 8).
[RequireComponent(typeof(XRSimpleInteractable))]
public class PressButton : MonoBehaviour
{
    [SerializeField] string buttonId = "power";

    void Awake()
    {
        GetComponent<XRSimpleInteractable>().selectEntered.AddListener(_ => TrainingEvents.RaiseButtonPressed(buttonId));
    }
}

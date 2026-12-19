using UnityEngine;
using UnityEngine.UI;

// Start button for the training at the centrifuge stop.
// When the stop is left (this object turns off), a running training is stopped.
public class TrainingStartPanel : MonoBehaviour
{
    [SerializeField] GameObject content;
    [SerializeField] Button startButton;
    [SerializeField] string trainingMode = "training";

    void Awake() => startButton.onClick.AddListener(() => TrainingEvents.RaiseModeSelected(trainingMode));

    void OnEnable()
    {
        content.SetActive(true);
        TrainingEvents.ModeSelected += OnModeSelected;
    }

    void OnDisable()
    {
        TrainingEvents.ModeSelected -= OnModeSelected;
        TrainingEvents.RaiseModeSelected("free");
    }

    void OnModeSelected(string mode) => content.SetActive(mode != trainingMode);
}

using System;

// Event contract between modules (PRD section 4).
// Modules never call each other directly: they raise and listen to these events.
// IDs use lower case with underscores: power, start, part_main, socket_main.
public static class TrainingEvents
{
    // mode: "free" or "training". Raised by: welcome panel. Listened by: TrainingManager.
    public static event Action<string> ModeSelected;
    public static void RaiseModeSelected(string mode) => ModeSelected?.Invoke(mode);

    // Raised by: interaction (ray select). Listened by: info panel.
    public static event Action<string> DeviceSelected;
    public static void RaiseDeviceSelected(string deviceId) => DeviceSelected?.Invoke(deviceId);

    // Raised by: safety checklist panel. Listened by: TrainingManager.
    public static event Action<string> ChecklistItemConfirmed;
    public static void RaiseChecklistItemConfirmed(string itemId) => ChecklistItemConfirmed?.Invoke(itemId);

    // socketId is empty when the part was not released into a socket.
    // Raised by: interaction. Listened by: TrainingManager.
    public static event Action<string, string> PartReleased;
    public static void RaisePartReleased(string partId, string socketId) => PartReleased?.Invoke(partId, socketId);

    // buttonId: "power" or "start". Raised by: interaction. Listened by: TrainingManager.
    public static event Action<string> ButtonPressed;
    public static void RaiseButtonPressed(string buttonId) => ButtonPressed?.Invoke(buttonId);

    // Raised by: parameter panel (interaction). Listened by: TrainingManager.
    public static event Action<string> ParameterSelected;
    public static void RaiseParameterSelected(string value) => ParameterSelected?.Invoke(value);

    // Raised by: TrainingManager. Listened by: instruction panel, interaction.
    public static event Action<int, string> StepChanged;
    public static void RaiseStepChanged(int stepIndex, string instruction) => StepChanged?.Invoke(stepIndex, instruction);

    // Raised by: TrainingManager. Listened by: warning UI, interaction (send part back, haptics).
    public static event Action<string> ActionRejected;
    public static void RaiseActionRejected(string reason) => ActionRejected?.Invoke(reason);

    // Raised by: TrainingManager. Listened by: device visuals (screen, light).
    public static event Action<bool> DevicePowerChanged;
    public static void RaiseDevicePowerChanged(bool isOn) => DevicePowerChanged?.Invoke(isOn);

    // Raised by: TrainingManager. Listened by: result panel.
    public static event Action<bool, int, float> TrainingFinished;
    public static void RaiseTrainingFinished(bool success, int errorCount, float durationSeconds)
        => TrainingFinished?.Invoke(success, errorCount, durationSeconds);
}

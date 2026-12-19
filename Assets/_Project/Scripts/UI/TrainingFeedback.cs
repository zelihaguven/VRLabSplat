using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;

// Sound and controller vibration for one training station (PRD "nice to have").
// Correct step: short chime and a light buzz. Wrong step: low buzz and a strong buzz.
// When the start step is accepted the device sound plays (centrifuge spin, oven fan).
public class TrainingFeedback : MonoBehaviour
{
    [SerializeField] TrainingManager manager;
    [SerializeField] AudioSource source;
    [SerializeField] AudioClip correct, wrong, success, fail, deviceRun;
    [SerializeField] string startButtonId = "start";

    HapticImpulsePlayer[] haptics;

    void Start() => haptics = FindObjectsByType<HapticImpulsePlayer>(FindObjectsSortMode.None);

    void OnEnable()
    {
        TrainingEvents.StepChanged += OnStep;
        TrainingEvents.ActionRejected += OnRejected;
        TrainingEvents.TrainingFinished += OnFinished;
    }

    void OnDisable()
    {
        TrainingEvents.StepChanged -= OnStep;
        TrainingEvents.ActionRejected -= OnRejected;
        TrainingEvents.TrainingFinished -= OnFinished;
        if (source != null) source.Stop();
    }

    void OnStep(int index, string _)
    {
        if (index == 0 || !manager.IsRunning) return; // the training just started
        var previous = manager.StepAt(index - 1);
        bool started = previous.expectedAction == TrainingStep.ActionType.Button && previous.expectedValue == startButtonId;
        source.PlayOneShot(started && deviceRun != null ? deviceRun : correct);
        Vibrate(0.25f, 0.08f);
    }

    void OnRejected(string _)
    {
        source.PlayOneShot(wrong);
        Vibrate(0.8f, 0.25f);
    }

    void OnFinished(bool ok, int errors, float seconds)
    {
        source.PlayOneShot(ok ? success : fail);
        Vibrate(0.5f, 0.3f);
    }

    void Vibrate(float amplitude, float duration)
    {
        if (haptics == null) return;
        foreach (var h in haptics)
            if (h != null) h.SendHapticImpulse(amplitude, duration);
    }
}

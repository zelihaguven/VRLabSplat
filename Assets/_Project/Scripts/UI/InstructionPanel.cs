using UnityEngine;
using UnityEngine.UI;

// Instruction panel (PRD): current step, error count and warnings.
public class InstructionPanel : MonoBehaviour
{
    [SerializeField] TrainingManager manager;
    [SerializeField] GameObject content;
    [SerializeField] string trainingMode = "training";
    [SerializeField] Text stepText;
    [SerializeField] Text progressText;
    [SerializeField] Image[] segments;
    [SerializeField] Text errorText;
    [SerializeField] Text warningText;
    [SerializeField] float warningSeconds = 3f;

    int errors;
    float warningUntil;

    void Awake() => content.SetActive(false);

    void OnEnable()
    {
        TrainingEvents.ModeSelected += OnModeSelected;
        TrainingEvents.StepChanged += OnStepChanged;
        TrainingEvents.ActionRejected += OnRejected;
        TrainingEvents.TrainingFinished += OnFinished;
    }

    void OnDisable()
    {
        TrainingEvents.ModeSelected -= OnModeSelected;
        TrainingEvents.StepChanged -= OnStepChanged;
        TrainingEvents.ActionRejected -= OnRejected;
        TrainingEvents.TrainingFinished -= OnFinished;
    }

    void Update()
    {
        if (warningText.text.Length > 0 && Time.time > warningUntil) warningText.text = "";
    }

    void OnModeSelected(string mode)
    {
        content.SetActive(mode == trainingMode);
        errors = 0;
        errorText.text = $"Hata 0 / {manager.MaxErrors}";
        warningText.text = "";
    }

    void OnStepChanged(int index, string instruction)
    {
        if (progressText == null) stepText.text = $"Adım {index + 1} / {manager.StepCount}\n{instruction}";
        else
        {
            progressText.text = $"Adım {index + 1} / {manager.StepCount}";
            stepText.text = instruction;
        }
        // Progress bar: done steps full blue, current step light blue, rest faint.
        for (int i = 0; i < segments.Length; i++)
            segments[i].color = i < index ? new Color(0.24f, 0.48f, 1f) : i == index ? new Color(0.62f, 0.74f, 1f) : new Color(1f, 1f, 1f, 0.18f);
        warningText.text = "";
    }

    void OnRejected(string reason)
    {
        errors++;
        errorText.text = $"Hata {errors} / {manager.MaxErrors}";
        warningText.text = "Uyarı: " + reason;
        warningUntil = Time.time + warningSeconds;
    }

    void OnFinished(bool success, int errorCount, float seconds) => content.SetActive(false);
}

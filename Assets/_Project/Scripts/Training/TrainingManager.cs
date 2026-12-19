using System.Collections.Generic;
using UnityEngine;

// Decides if an action is right or wrong, counts errors and moves through the steps (PRD sections 3-4).
// It only talks to other modules through TrainingEvents.
public class TrainingManager : MonoBehaviour
{
    [SerializeField] List<TrainingStep> steps = new List<TrainingStep>();
    [Tooltip("With this many errors or more the result is 'failed'.")]
    [SerializeField] int maxErrors = 3;
    [Tooltip("Mode name that starts this training (one manager per device).")]
    [SerializeField] string trainingMode = "training";
    [SerializeField] string powerButtonId = "power";
    [SerializeField] string parameterError = "Yanlış devir değeri seçildi.";

    int current = -1;
    int errorCount;
    float startTime;
    bool powerOn;

    public bool IsRunning => current >= 0 && current < steps.Count;
    public int ErrorCount => errorCount;
    public int StepCount => steps.Count;
    public int MaxErrors => maxErrors;
    public TrainingStep StepAt(int index) => steps[index];

    void OnEnable()
    {
        TrainingEvents.ModeSelected += OnModeSelected;
        TrainingEvents.ChecklistItemConfirmed += OnChecklist;
        TrainingEvents.PartReleased += OnPartReleased;
        TrainingEvents.ButtonPressed += OnButton;
        TrainingEvents.ParameterSelected += OnParameter;
    }

    void OnDisable()
    {
        TrainingEvents.ModeSelected -= OnModeSelected;
        TrainingEvents.ChecklistItemConfirmed -= OnChecklist;
        TrainingEvents.PartReleased -= OnPartReleased;
        TrainingEvents.ButtonPressed -= OnButton;
        TrainingEvents.ParameterSelected -= OnParameter;
    }

    void OnModeSelected(string mode)
    {
        if (mode == trainingMode) { StartTraining(); return; }
        // Free exploration: no steps are checked.
        current = -1;
        SetPower(false);
    }

    public void StartTraining()
    {
        steps.Sort((a, b) => a.order.CompareTo(b.order));
        current = 0;
        errorCount = 0;
        startTime = Time.time;
        SetPower(false);
        TrainingEvents.RaiseStepChanged(current, steps[current].instruction);
    }

    void OnChecklist(string itemId) => Check(TrainingStep.ActionType.Checklist, itemId, "Önce yönergedeki adımı tamamla.");

    // A part dropped outside a socket counts as an error (PRD test table); the part goes back to its start.
    void OnPartReleased(string partId, string socketId)
    {
        if (string.IsNullOrEmpty(socketId)) { Check(TrainingStep.ActionType.Part, "", "Parça yere düştü, başlangıç yerine döndü."); return; }
        Check(TrainingStep.ActionType.Part, socketId, "Parça yanlış yere ya da yanlış zamanda kondu.");
    }

    void OnButton(string buttonId) => Check(TrainingStep.ActionType.Button, buttonId, "Bu düğmeye şimdi basılmamalı.");

    void OnParameter(string value) => Check(TrainingStep.ActionType.Parameter, value, parameterError);

    void Check(TrainingStep.ActionType type, string value, string reason)
    {
        if (!IsRunning)
        {
            // In free exploration the power button still works, so the device can be tried out.
            if (type == TrainingStep.ActionType.Button && value == powerButtonId) SetPower(!powerOn);
            return;
        }
        var step = steps[current];
        if (step.expectedAction == type && step.expectedValue == value)
        {
            if (type == TrainingStep.ActionType.Button && value == powerButtonId) SetPower(!powerOn);
            Advance();
        }
        else
        {
            errorCount++;
            TrainingEvents.RaiseActionRejected(reason);
        }
    }

    void Advance()
    {
        current++;
        if (current < steps.Count)
        {
            TrainingEvents.RaiseStepChanged(current, steps[current].instruction);
            return;
        }
        bool success = errorCount < maxErrors;
        TrainingEvents.RaiseTrainingFinished(success, errorCount, Time.time - startTime);
    }

    void SetPower(bool on)
    {
        powerOn = on;
        TrainingEvents.RaiseDevicePowerChanged(on);
    }
}

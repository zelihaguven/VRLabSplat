using UnityEngine;

// Shows a bobbing arrow above the object the current training step is about.
// Targets are listed in step order (one per TrainingStep).
public class StepHighlighter : MonoBehaviour
{
    [SerializeField] Transform arrow;
    [SerializeField] string trainingMode = "training";
    [SerializeField] Transform[] targets;
    [SerializeField] float height = 0.12f;
    [SerializeField] float bob = 0.03f;

    Transform current;

    void Awake() => arrow.gameObject.SetActive(false);

    void OnEnable()
    {
        TrainingEvents.StepChanged += OnStep;
        TrainingEvents.ModeSelected += OnMode;
        TrainingEvents.TrainingFinished += OnFinished;
    }

    void OnDisable()
    {
        TrainingEvents.StepChanged -= OnStep;
        TrainingEvents.ModeSelected -= OnMode;
        TrainingEvents.TrainingFinished -= OnFinished;
    }

    void OnStep(int index, string _)
    {
        current = index < targets.Length ? targets[index] : null;
        arrow.gameObject.SetActive(current != null);
    }

    void OnMode(string mode)
    {
        if (mode != trainingMode) Hide();
    }

    void OnFinished(bool success, int errors, float seconds) => Hide();

    void Hide()
    {
        current = null;
        arrow.gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        if (current == null) return;
        arrow.position = current.position + Vector3.up * (height + Mathf.Sin(Time.time * 4f) * bob);
        var cam = Camera.main;
        if (cam == null) return;
        var d = arrow.position - cam.transform.position;
        d.y = 0;
        if (d.sqrMagnitude > 0.0001f) arrow.rotation = Quaternion.LookRotation(d);
    }
}

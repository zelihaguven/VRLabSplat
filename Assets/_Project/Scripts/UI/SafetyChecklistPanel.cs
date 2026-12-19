using UnityEngine;
using UnityEngine.UI;

// Safety checklist (PRD stage 4). Each button confirms one item; an item is ticked only
// if TrainingManager accepts it (right order).
public class SafetyChecklistPanel : MonoBehaviour
{
    [System.Serializable]
    public struct Item
    {
        public Button button;
        public Text label;
        public string itemId;
    }

    [SerializeField] GameObject content;
    [SerializeField] string trainingMode = "training";
    [SerializeField] Item[] items;
    [SerializeField] Color doneColor = new Color(0.25f, 0.65f, 0.3f);

    string[] texts;
    Color[] colors;
    int done;
    bool rejected;

    void Awake()
    {
        texts = new string[items.Length];
        colors = new Color[items.Length];
        for (int i = 0; i < items.Length; i++)
        {
            int index = i;
            texts[i] = items[i].label.text;
            colors[i] = items[i].label.color;
            items[i].button.onClick.AddListener(() => Confirm(index));
        }
        content.SetActive(false);
    }

    void OnEnable()
    {
        TrainingEvents.ModeSelected += OnModeSelected;
        TrainingEvents.TrainingFinished += OnFinished;
    }

    void OnDisable()
    {
        TrainingEvents.ModeSelected -= OnModeSelected;
        TrainingEvents.TrainingFinished -= OnFinished;
    }

    void OnModeSelected(string mode)
    {
        bool training = mode == trainingMode;
        content.SetActive(training);
        if (!training) return;
        done = 0;
        for (int i = 0; i < items.Length; i++)
        {
            items[i].label.text = texts[i];
            items[i].label.color = colors[i];
            items[i].button.interactable = true;
        }
    }

    void OnFinished(bool success, int errors, float seconds) => content.SetActive(false);

    void Confirm(int i)
    {
        rejected = false;
        TrainingEvents.ActionRejected += OnRejected;
        TrainingEvents.RaiseChecklistItemConfirmed(items[i].itemId);
        TrainingEvents.ActionRejected -= OnRejected;
        if (rejected) return;

        items[i].label.text = texts[i] + "  (tamam)";
        items[i].label.color = doneColor;
        items[i].button.interactable = false;
        if (++done == items.Length) content.SetActive(false);
    }

    void OnRejected(string _) => rejected = true;
}

using UnityEngine;
using UnityEngine.UI;

// Result screen (PRD stage 8): success or fail, time and error count.
public class ResultPanel : MonoBehaviour
{
    [SerializeField] GameObject content;
    [SerializeField] string trainingMode = "training";
    [SerializeField] Text titleText;
    [SerializeField] Text detailText;
    [SerializeField] Button retryButton;
    [SerializeField] Button closeButton;

    void Awake()
    {
        content.SetActive(false);
        retryButton.onClick.AddListener(() =>
        {
            content.SetActive(false);
            TrainingEvents.RaiseModeSelected(trainingMode);
        });
        // Closing goes back to free mode, so the start panel and stop buttons come back.
        closeButton.onClick.AddListener(() => TrainingEvents.RaiseModeSelected("free"));
    }

    void OnEnable()
    {
        TrainingEvents.TrainingFinished += OnFinished;
        TrainingEvents.ModeSelected += OnModeSelected;
    }

    void OnDisable()
    {
        TrainingEvents.TrainingFinished -= OnFinished;
        TrainingEvents.ModeSelected -= OnModeSelected;
    }

    // A new run or leaving the station closes the old result.
    void OnModeSelected(string mode) => content.SetActive(false);

    void OnFinished(bool success, int errorCount, float seconds)
    {
        titleText.text = success ? "Eğitim Tamamlandı" : "Eğitim Başarısız";
        int m = Mathf.FloorToInt(seconds / 60f);
        int s = Mathf.FloorToInt(seconds % 60f);
        detailText.text = $"Süre: {m:00}:{s:00}\nHata sayısı: {errorCount}"
            + (success ? "" : "\n(3 veya daha fazla hata yapıldı)");
        content.SetActive(true);
    }
}

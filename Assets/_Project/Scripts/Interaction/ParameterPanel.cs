using UnityEngine;
using UnityEngine.UI;

// Speed selection on the device (PRD stage 7). Each button sends its value with ParameterSelected.
public class ParameterPanel : MonoBehaviour
{
    [System.Serializable]
    public struct Option
    {
        public Button button;
        public string value;
    }

    [SerializeField] Option[] options;

    void Awake()
    {
        foreach (var o in options)
        {
            var value = o.value;
            o.button.onClick.AddListener(() => TrainingEvents.RaiseParameterSelected(value));
        }
    }
}

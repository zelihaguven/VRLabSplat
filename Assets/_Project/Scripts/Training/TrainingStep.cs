using UnityEngine;

// One step of the training scenario, stored as an asset in Assets/_Project/Data (PRD section 4).
// When the device is decided, only these assets change, not the code.
[CreateAssetMenu(fileName = "Step", menuName = "VR Lab/Training Step")]
public class TrainingStep : ScriptableObject
{
    public enum ActionType { Checklist, Part, Button, Parameter }

    public int order;
    [TextArea] public string instruction;
    public ActionType expectedAction;
    // e.g. "socket_main", "power", "200"
    public string expectedValue;
}

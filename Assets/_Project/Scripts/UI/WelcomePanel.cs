using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

// Welcome panel and mode choice (PRD stage 1). Training mode also teleports the user to the device.
public class WelcomePanel : MonoBehaviour
{
    [SerializeField] GameObject content;
    [SerializeField] Button freeButton;
    [SerializeField] Button trainingButton;
    [SerializeField] Transform trainingAnchor;

    TeleportationProvider teleport;

    void Awake()
    {
        teleport = FindFirstObjectByType<TeleportationProvider>();
        freeButton.onClick.AddListener(() => Choose("free"));
        trainingButton.onClick.AddListener(() => Choose("training"));
    }

    void Choose(string mode)
    {
        content.SetActive(false);
        if (mode == "training" && trainingAnchor != null && teleport != null)
        {
            teleport.QueueTeleportRequest(new TeleportRequest
            {
                destinationPosition = trainingAnchor.position,
                destinationRotation = trainingAnchor.rotation,
                matchOrientation = MatchOrientation.TargetUpAndForward
            });
        }
        TrainingEvents.RaiseModeSelected(mode);
    }
}

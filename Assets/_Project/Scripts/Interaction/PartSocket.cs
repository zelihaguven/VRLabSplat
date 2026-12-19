using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Socket for a part (PRD stage 5). When a part snaps in, PartReleased(partId, socketId) is raised.
// If TrainingManager rejects it (wrong time), the part is sent back to its start position.
// A new training run also empties the socket.
[RequireComponent(typeof(XRSocketInteractor))]
public class PartSocket : MonoBehaviour
{
    [SerializeField] string socketId = "socket_main";

    XRSocketInteractor socket;
    bool rejected;

    void Awake()
    {
        socket = GetComponent<XRSocketInteractor>();
        socket.selectEntered.AddListener(args =>
        {
            var part = args.interactableObject.transform.GetComponent<PartGrabbable>();
            if (part == null) return;
            rejected = false;
            TrainingEvents.ActionRejected += OnRejected;
            TrainingEvents.RaisePartReleased(part.PartId, socketId);
            TrainingEvents.ActionRejected -= OnRejected;
            if (rejected) StartCoroutine(Eject(part));
        });
    }

    void OnEnable() => TrainingEvents.ModeSelected += OnModeSelected;
    void OnDisable()
    {
        TrainingEvents.ModeSelected -= OnModeSelected;
        // Station hidden: give the part back so it does not stay floating in the scene.
        if (socket != null && socket.hasSelection)
        {
            var selected = socket.firstInteractableSelected;
            var part = selected.transform.GetComponent<PartGrabbable>();
            if (socket.interactionManager != null) socket.interactionManager.SelectExit((UnityEngine.XR.Interaction.Toolkit.Interactors.IXRSelectInteractor)socket, selected);
            if (part != null) part.ReturnToStart();
        }
    }

    void OnRejected(string _) => rejected = true;

    void OnModeSelected(string mode)
    {
        if (!socket.hasSelection) return;
        var part = socket.firstInteractableSelected.transform.GetComponent<PartGrabbable>();
        if (part != null) StartCoroutine(Eject(part));
    }

    IEnumerator Eject(PartGrabbable part)
    {
        // Leave the selection callback first, then let go of the part.
        yield return null;
        socket.socketActive = false;
        yield return null;
        part.ReturnToStart();
        yield return new WaitForSeconds(0.5f);
        socket.socketActive = true;
    }
}

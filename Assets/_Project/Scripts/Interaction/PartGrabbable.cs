using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// A part the user can grab (PRD stage 5). If it is let go anywhere but a socket,
// PartReleased is raised with an empty socket id and the part goes back to where it started.
[RequireComponent(typeof(XRGrabInteractable))]
public class PartGrabbable : MonoBehaviour
{
    [SerializeField] string partId = "part_main";
    public string PartId => partId;

    XRGrabInteractable grab;
    Rigidbody body;
    Transform startParent;
    Vector3 startPos;
    Quaternion startRot;
    bool checking;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        body = GetComponent<Rigidbody>();
        startParent = transform.parent;
        startPos = transform.position;
        startRot = transform.rotation;
        grab.selectExited.AddListener(args =>
        {
            if (!(args.interactorObject is XRSocketInteractor)) StartCoroutine(CheckDropped());
        });
    }

    IEnumerator CheckDropped()
    {
        // Give a socket a moment to take the part.
        checking = true;
        yield return new WaitForSeconds(0.25f);
        checking = false;
        if (grab.isSelected) yield break;
        TrainingEvents.RaisePartReleased(partId, "");
        ReturnToStart();
    }

    void OnEnable() => checking = false;

    // Safety net: a free part left outside its station (e.g. the station was hidden while it was held)
    // goes back, so it never floats in the scene or blocks the controller ray.
    void LateUpdate()
    {
        if (!checking && !grab.isSelected && transform.parent != startParent) ReturnToStart();
    }

    public void ReturnToStart()
    {
        if (body != null)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        transform.SetParent(startParent, true); // the socket may have moved it to the scene root
        transform.SetPositionAndRotation(startPos, startRot);
    }
}

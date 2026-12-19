using UnityEngine;
using UnityEngine.UI;

// A small label on an object in the panorama. Pressing it opens or closes a card with a short description.
public class InfoMarker : MonoBehaviour
{
    [SerializeField] Button button;
    [SerializeField] GameObject card;
    [SerializeField] bool startOpen;

    void Awake() => button.onClick.AddListener(() => card.SetActive(!card.activeSelf));

    void OnEnable() => card.SetActive(startOpen);
}

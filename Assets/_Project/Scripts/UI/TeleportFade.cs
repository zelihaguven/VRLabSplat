using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Locomotion;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

// Put on the XR camera. After every teleport the view starts black and fades in,
// so the jump between teleport anchors feels less abrupt.
public class TeleportFade : MonoBehaviour
{
    [SerializeField] TeleportationProvider provider;
    [SerializeField] float fadeInTime = 0.4f;

    CanvasGroup group;
    float elapsed;

    void Awake()
    {
        if (provider == null) provider = FindFirstObjectByType<TeleportationProvider>();

        // Black panel 10 cm in front of the camera, covering the whole view.
        var panel = new GameObject("TeleportFadePanel", typeof(RectTransform));
        panel.transform.SetParent(transform, false);
        panel.transform.localPosition = new Vector3(0f, 0f, 0.1f);
        var canvas = panel.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1000;
        ((RectTransform)panel.transform).sizeDelta = new Vector2(1f, 1f);

        group = panel.AddComponent<CanvasGroup>();
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        var image = new GameObject("Black", typeof(RectTransform)).AddComponent<Image>();
        image.transform.SetParent(panel.transform, false);
        image.color = Color.black;
        image.raycastTarget = false;
        image.rectTransform.anchorMin = Vector2.zero;
        image.rectTransform.anchorMax = Vector2.one;
        image.rectTransform.offsetMin = Vector2.zero;
        image.rectTransform.offsetMax = Vector2.zero;

        elapsed = fadeInTime;
    }

    void OnEnable()
    {
        if (provider != null) provider.locomotionEnded += OnTeleported;
    }

    void OnDisable()
    {
        if (provider != null) provider.locomotionEnded -= OnTeleported;
    }

    void OnTeleported(LocomotionProvider _)
    {
        elapsed = 0f;
        group.alpha = 1f;
    }

    void Update()
    {
        if (elapsed >= fadeInTime) return;
        elapsed += Time.deltaTime;
        group.alpha = 1f - Mathf.Clamp01(elapsed / fadeInTime);
    }
}

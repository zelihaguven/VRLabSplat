using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

// 360° tour: each stop is one panorama shown as the skybox.
// Hotspot buttons around the user jump to another stop with a short fade.
public class PanoramaTour : MonoBehaviour
{
    [System.Serializable]
    public class Hotspot
    {
        public int target;          // index of the stop to go to
        public float yaw;           // world direction in degrees (0 = +Z)
        public float pitch = -12f;  // below eye level
    }

    [System.Serializable]
    public class Stop
    {
        public string name;
        public Texture2D panorama;
        public float rotation;      // skybox rotation so the image lines up with the room
        public Hotspot[] hotspots;
        public GameObject content;      // training panels of this stop (optional)
        public GameObject tourContent;  // info markers shown in the free tour (optional)
        public bool overrideLook;   // face lookYaw on arrival instead of the image centre
        public float lookYaw;
        public GameObject splat;    // 3D Gaussian splat made from this panorama (optional)
    }

    [SerializeField] Stop[] stops;
    [SerializeField] int startStop;
    [SerializeField] Material skybox;
    [SerializeField] float hotspotDistance = 2.5f;
    [SerializeField] float fadeTime = 0.35f;
    [SerializeField] bool hideHotspotsAtStart = true;  // the welcome panel is shown first
    [SerializeField] Sprite buttonSprite;
    [SerializeField] GameObject welcomePanel;

    Transform hotspotRoot;
    CanvasGroup fade;
    Font font;
    bool busy;
    bool inMenu;     // welcome panel is open
    bool training;   // true: device training panels; false: tour info markers and stop buttons
    int current;

    void Start()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        hotspotRoot = new GameObject("Hotspots").transform;
        CreateFade();
        inMenu = hideHotspotsAtStart;
        Show(startStop);
        hotspotRoot.gameObject.SetActive(!inMenu);
    }

    // Free tour: info markers on the objects and buttons to the other stops.
    public void StartTour()
    {
        inMenu = false;
        training = false;
        if (welcomePanel != null) welcomePanel.SetActive(false);
        Show(current);
        hotspotRoot.gameObject.SetActive(true);
    }

    public void ShowHotspots() => StartTour();

    // Device training at one stop (stop buttons are hidden, the panels have their own way back).
    public void StartTraining(int index)
    {
        if (busy) return;
        inMenu = false;
        training = true;
        if (welcomePanel != null) welcomePanel.SetActive(false);
        Go(index);
    }

    // Back to the start spot with the welcome panel (main menu).
    public void ShowMenu()
    {
        if (!busy) StartCoroutine(MenuRoutine());
    }

    IEnumerator MenuRoutine()
    {
        busy = true;
        yield return Fade(0f, 1f);
        inMenu = true;
        training = false;
        Show(startStop);
        if (welcomePanel != null) welcomePanel.SetActive(true);
        hotspotRoot.gameObject.SetActive(false);
        yield return Fade(1f, 0f);
        busy = false;
    }

    public void Go(int index)
    {
        if (!busy && index >= 0 && index < stops.Length && stops[index].panorama != null)
            StartCoroutine(GoRoutine(index));
    }

    IEnumerator GoRoutine(int index)
    {
        busy = true;
        yield return Fade(0f, 1f);
        Show(index);
        hotspotRoot.gameObject.SetActive(!training && !inMenu);
        yield return Fade(1f, 0f);
        busy = false;
    }

    void Show(int index)
    {
        current = index;
        var stop = stops[index];
        skybox.SetTexture("_MainTex", stop.panorama);
        skybox.SetFloat("_Rotation", stop.rotation);
        RenderSettings.skybox = skybox;

        foreach (var s in stops)
        {
            if (s.splat != null) s.splat.SetActive(s == stop);
            if (s.content != null) s.content.SetActive(false);
            if (s.tourContent != null) s.tourContent.SetActive(false);
        }
        var shown = training ? stop.content : stop.tourContent;
        if (!inMenu && shown != null) shown.SetActive(true);

        // Turn the user toward the main view of this panorama.
        var origin = FindFirstObjectByType<Unity.XR.CoreUtils.XROrigin>();
        if (origin != null) origin.MatchOriginUpCameraForward(Vector3.up, Quaternion.Euler(0, stop.overrideLook ? stop.lookYaw : 90f - stop.rotation, 0) * Vector3.forward);

        foreach (Transform child in hotspotRoot) Destroy(child.gameObject);
        foreach (var h in stop.hotspots)
        {
            if (h.target < 0 || h.target >= stops.Length || stops[h.target].panorama == null) continue;
            CreateHotspot(h, stops[h.target].name);
        }
    }

    void CreateHotspot(Hotspot h, string label)
    {
        var cam = Camera.main.transform;
        var dir = Quaternion.Euler(-h.pitch, h.yaw, 0) * Vector3.forward;
        var go = new GameObject("Hotspot_" + label, typeof(RectTransform), typeof(Canvas));
        go.transform.SetParent(hotspotRoot, false);
        go.transform.position = new Vector3(cam.position.x, cam.position.y, cam.position.z) + dir * hotspotDistance;
        go.transform.rotation = Quaternion.LookRotation(new Vector3(dir.x, 0, dir.z));
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main; // set before the raycaster registers the canvas
        go.AddComponent<TrackedDeviceGraphicRaycaster>();
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(420, 130);  // tall enough to hit easily with the ray
        rt.localScale = Vector3.one * 0.0008f * hotspotDistance;

        // Button as a child of the canvas, like the other panels.
        var buttonGo = new GameObject("Button", typeof(RectTransform));
        buttonGo.transform.SetParent(go.transform, false);
        var brt = buttonGo.GetComponent<RectTransform>();
        brt.sizeDelta = rt.sizeDelta;
        var img = buttonGo.AddComponent<Image>();
        img.sprite = buttonSprite;
        img.type = Image.Type.Sliced;
        img.color = new Color(0.1f, 0.35f, 0.8f, 0.8f);
        var button = buttonGo.AddComponent<Button>();
        button.targetGraphic = img;
        var colors = button.colors;
        colors.highlightedColor = new Color(1f, 0.9f, 0.4f);  // clear hover feedback
        colors.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        button.colors = colors;
        int target = h.target;
        button.onClick.AddListener(() => Go(target));

        var textGo = new GameObject("Label", typeof(RectTransform));
        textGo.transform.SetParent(buttonGo.transform, false);
        var text = textGo.AddComponent<Text>();
        text.rectTransform.sizeDelta = rt.sizeDelta;
        text.font = font;
        text.fontSize = 38;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;
        text.text = "→ " + label;
        text.raycastTarget = false;
    }

    void CreateFade()
    {
        var cam = Camera.main.transform;
        var go = new GameObject("Fade", typeof(RectTransform), typeof(Canvas));
        go.transform.SetParent(cam, false);
        go.transform.localPosition = new Vector3(0, 0, 0.1f);
        var canvas = go.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 1000;
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(1, 1);
        go.AddComponent<Image>().color = Color.black;
        fade = go.AddComponent<CanvasGroup>();
        fade.alpha = 0f;
        fade.blocksRaycasts = false;
        fade.interactable = false;
    }

    IEnumerator Fade(float from, float to)
    {
        for (float t = 0; t < fadeTime; t += Time.deltaTime)
        {
            fade.alpha = Mathf.Lerp(from, to, t / fadeTime);
            yield return null;
        }
        fade.alpha = to;
    }
}

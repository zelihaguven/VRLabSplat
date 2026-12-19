using UnityEngine;

// Shows the device power state on its screen (PRD: DevicePowerChanged).
public class DeviceVisuals : MonoBehaviour
{
    [SerializeField] Renderer screen;
    [SerializeField] Color offColor = new Color(0.08f, 0.08f, 0.1f);
    [SerializeField] Color onColor = new Color(0.2f, 0.75f, 1f);

    MaterialPropertyBlock block;

    void Awake()
    {
        block = new MaterialPropertyBlock();
        SetColor(offColor);
    }

    void OnEnable() => TrainingEvents.DevicePowerChanged += OnPower;
    void OnDisable() => TrainingEvents.DevicePowerChanged -= OnPower;

    void OnPower(bool isOn) => SetColor(isOn ? onColor : offColor);

    void SetColor(Color c)
    {
        if (screen == null) return;
        if (block == null) block = new MaterialPropertyBlock();
        screen.GetPropertyBlock(block);
        block.SetColor("_BaseColor", c);
        screen.SetPropertyBlock(block);
    }
}

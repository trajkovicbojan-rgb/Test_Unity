using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class FpsCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText;

    [SerializeField]
    [Min(0.05f)]
    [Tooltip("How often the displayed FPS value is recalculated.")]
    private float updateInterval = 0.25f;

    [SerializeField] private string displayFormat = "{0:0} FPS";

    [SerializeField] private bool colorByFps = true;
    [SerializeField] private Color highFpsColor = Color.green;
    [SerializeField] private Color mediumFpsColor = Color.yellow;
    [SerializeField] private Color lowFpsColor = Color.red;
    [SerializeField] private int highFpsThreshold = 50;
    [SerializeField] private int mediumFpsThreshold = 30;

    private float elapsed;
    private int frames;
    private float currentFps;

    public float CurrentFps => currentFps;

    private void Awake()
    {
        if (fpsText == null)
            fpsText = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        elapsed += Time.unscaledDeltaTime;
        frames++;

        if (elapsed < updateInterval)
            return;

        currentFps = frames / elapsed;
        fpsText.SetText(displayFormat, currentFps);

        if (colorByFps)
            fpsText.color = GetFpsColor(currentFps);

        elapsed = 0f;
        frames = 0;
    }

    private Color GetFpsColor(float fps)
    {
        if (fps >= highFpsThreshold)
            return highFpsColor;

        if (fps >= mediumFpsThreshold)
            return mediumFpsColor;

        return lowFpsColor;
    }
}

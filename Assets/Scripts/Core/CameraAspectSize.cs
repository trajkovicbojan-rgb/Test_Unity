using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteAlways]
public sealed class CameraAspectSize : MonoBehaviour
{
    [SerializeField] private float mobileOrthographicSize = 10f;
    [SerializeField] private float desktopOrthographicSize = 5f;

    [SerializeField]
    [Tooltip("Width/height below this is treated as a mobile (portrait) aspect.")]
    private float mobileAspectThreshold = 1f;

    private Camera cam;
    private int lastWidth;
    private int lastHeight;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        ApplySize();
    }

    private void OnEnable()
    {
        if (cam == null)
            cam = GetComponent<Camera>();

        ApplySize();
    }

    private void Update()
    {
        if (Screen.width == lastWidth && Screen.height == lastHeight)
            return;

        ApplySize();
    }

    private void ApplySize()
    {
        if (cam == null)
            return;

        lastWidth = Screen.width;
        lastHeight = Screen.height;

        float aspect = (float)lastWidth / lastHeight;
        bool isMobileAspect = aspect < mobileAspectThreshold;

        cam.orthographic = true;
        cam.orthographicSize = isMobileAspect ? mobileOrthographicSize : desktopOrthographicSize;
    }
}

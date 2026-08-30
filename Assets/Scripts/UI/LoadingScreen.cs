using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class LoadingScreen : MonoBehaviour
{
    [SerializeField] private Canvas canvas;
    [SerializeField] private Slider progressBar;
    [SerializeField] private TextMeshProUGUI progressText;

    private void Awake()
    {
        if (canvas == null)
            canvas = GetComponent<Canvas>();

        if (canvas != null)
        {
            canvas.overrideSorting = true;
            canvas.sortingOrder = 1000;
        }
    }

    private void OnEnable()
    {
        GameSceneManager.Instance.OnLoadingProgress += HandleLoadingProgress;
        HandleLoadingProgress(0f);
    }

    private void OnDisable()
    {
        if (GameSceneManager.Instance != null)
            GameSceneManager.Instance.OnLoadingProgress -= HandleLoadingProgress;
    }

    private void HandleLoadingProgress(float progress)
    {
        if (progressBar != null)
            progressBar.value = progress;

        if (progressText != null)
            progressText.text = $"Loading... {Mathf.RoundToInt(progress * 100f)}%";
    }
}

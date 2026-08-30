using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class GameSceneManager : Singleton<GameSceneManager>
{
    private const string LoadingSceneName = "Loading";
    private const string BootstrapSceneName = "Bootstrap";

    [SerializeField] private float minLoadingDuration = 1f;

    public bool IsLoading { get; private set; }
    public string CurrentSceneName { get; private set; }

    public event Action<float> OnLoadingProgress;
    public event Action<string> OnSceneLoaded;

    protected override void Awake()
    {
        base.Awake();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += HandleSceneLoaded;
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
        SceneManager.activeSceneChanged += HandleActiveSceneChanged;
        SceneServicesEnforcer.Initialize();
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= HandleSceneLoaded;
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
        SceneManager.activeSceneChanged -= HandleActiveSceneChanged;
        SceneServicesEnforcer.Clear();
    }

    public void LoadSceneAsync(string sceneName)
    {
        if (IsLoading)
            return;

        StartCoroutine(LoadSceneRoutine(sceneName));
    }

    private IEnumerator LoadSceneRoutine(string sceneName)
    {
        IsLoading = true;
        float loadStartedAt = Time.unscaledTime;

        Scene previousScene = SceneManager.GetActiveScene();

        yield return ShowLoadingScreen();
        ReportLoadingProgress(0f, loadStartedAt);

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        if (operation == null)
        {
            yield return HideLoadingScreen();
            IsLoading = false;
            yield break;
        }

        operation.allowSceneActivation = false;

        while (operation.progress < 0.9f)
        {
            ReportLoadingProgress(operation.progress / 0.9f, loadStartedAt);
            yield return null;
        }

        operation.allowSceneActivation = true;
        yield return operation;

        Scene newScene = SceneManager.GetSceneByName(sceneName);
        if (newScene.IsValid() && newScene.isLoaded)
            SceneManager.SetActiveScene(newScene);

        if (previousScene.IsValid() && previousScene.isLoaded && previousScene != newScene && previousScene.name != BootstrapSceneName)
            yield return SceneManager.UnloadSceneAsync(previousScene);

        yield return WaitForMinimumLoadingDuration(loadStartedAt);

        OnLoadingProgress?.Invoke(1f);
        yield return HideLoadingScreen();

        CurrentSceneName = sceneName;
        IsLoading = false;
        OnSceneLoaded?.Invoke(sceneName);
    }

    private void ReportLoadingProgress(float realProgress, float loadStartedAt)
    {
        float timeProgress = Mathf.Clamp01((Time.unscaledTime - loadStartedAt) / minLoadingDuration);
        OnLoadingProgress?.Invoke(Mathf.Min(realProgress, timeProgress));
    }

    private IEnumerator WaitForMinimumLoadingDuration(float loadStartedAt)
    {
        while (Time.unscaledTime - loadStartedAt < minLoadingDuration)
        {
            ReportLoadingProgress(1f, loadStartedAt);
            yield return null;
        }
    }

    private IEnumerator ShowLoadingScreen()
    {
        Scene loadingScene = SceneManager.GetSceneByName(LoadingSceneName);
        if (loadingScene.IsValid() && loadingScene.isLoaded)
            yield break;

        AsyncOperation loadingOperation = SceneManager.LoadSceneAsync(LoadingSceneName, LoadSceneMode.Additive);
        if (loadingOperation == null)
            yield break;

        loadingOperation.allowSceneActivation = true;
        yield return loadingOperation;
    }

    private IEnumerator HideLoadingScreen()
    {
        Scene loadingScene = SceneManager.GetSceneByName(LoadingSceneName);
        if (!loadingScene.IsValid() || !loadingScene.isLoaded)
            yield break;

        yield return SceneManager.UnloadSceneAsync(loadingScene);
    }

    private void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        SceneServicesEnforcer.NotifySceneLoaded(scene);
    }

    private void HandleSceneUnloaded(Scene scene)
    {
        SceneServicesEnforcer.NotifySceneUnloaded(scene);
    }

    private void HandleActiveSceneChanged(Scene previousScene, Scene newScene)
    {
        SceneServicesEnforcer.EnforceActiveSceneOnly();
    }
}

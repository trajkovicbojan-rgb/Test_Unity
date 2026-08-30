using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class SceneServicesEnforcer
{
    private readonly struct SceneServiceCache
    {
        public readonly Camera[] Cameras;
        public readonly AudioListener[] Listeners;
        public readonly EventSystem[] EventSystems;

        public SceneServiceCache(Camera[] cameras, AudioListener[] listeners, EventSystem[] eventSystems)
        {
            Cameras = cameras;
            Listeners = listeners;
            EventSystems = eventSystems;
        }
    }

    private static readonly Dictionary<ulong, SceneServiceCache> Cache = new();

    public static void Initialize()
    {
        Cache.Clear();

        for (int i = 0; i < SceneManager.sceneCount; i++)
            CacheScene(SceneManager.GetSceneAt(i));

        EnforceActiveSceneOnly();
    }

    public static void Clear()
    {
        Cache.Clear();
    }

    public static void NotifySceneLoaded(Scene scene)
    {
        CacheScene(scene);
        EnforceActiveSceneOnly();
    }

    public static void NotifySceneUnloaded(Scene scene)
    {
        if (TryGetCacheKey(scene, out ulong key))
            Cache.Remove(key);

        EnforceActiveSceneOnly();
    }

    public static void EnforceActiveSceneOnly()
    {
        int sceneCount = SceneManager.sceneCount;
        Scene activeScene = SceneManager.GetActiveScene();

        for (int i = 0; i < sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!TryGetCached(scene, out SceneServiceCache cached))
                continue;

            bool enableServices = sceneCount == 1 || scene == activeScene;
            Apply(cached, enableServices);
        }
    }

    private static bool TryGetCached(Scene scene, out SceneServiceCache cached)
    {
        if (!TryGetCacheKey(scene, out ulong key))
        {
            cached = default;
            return false;
        }

        if (Cache.TryGetValue(key, out cached))
            return true;

        if (!CacheScene(scene))
        {
            cached = default;
            return false;
        }

        return Cache.TryGetValue(key, out cached);
    }

    private static bool TryGetCacheKey(Scene scene, out ulong key)
    {
        if (!scene.IsValid() || !scene.isLoaded)
        {
            key = default;
            return false;
        }

        key = scene.handle.GetRawData();
        return true;
    }

    private static bool CacheScene(Scene scene)
    {
        if (!TryGetCacheKey(scene, out ulong key))
            return false;

        var cameras = new List<Camera>();
        var listeners = new List<AudioListener>();
        var eventSystems = new List<EventSystem>();

        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
            CollectFromHierarchy(roots[i].transform, cameras, listeners, eventSystems);

        Cache[key] = new SceneServiceCache(
            cameras.ToArray(),
            listeners.ToArray(),
            eventSystems.ToArray());

        return true;
    }

    private static void CollectFromHierarchy(
        Transform transform,
        List<Camera> cameras,
        List<AudioListener> listeners,
        List<EventSystem> eventSystems)
    {
        if (transform.TryGetComponent(out Camera camera))
            cameras.Add(camera);

        if (transform.TryGetComponent(out AudioListener listener))
            listeners.Add(listener);

        if (transform.TryGetComponent(out EventSystem eventSystem))
            eventSystems.Add(eventSystem);

        for (int i = 0; i < transform.childCount; i++)
            CollectFromHierarchy(transform.GetChild(i), cameras, listeners, eventSystems);
    }

    private static void Apply(SceneServiceCache cache, bool enabled)
    {
        for (int i = 0; i < cache.Cameras.Length; i++)
            cache.Cameras[i].enabled = enabled;

        for (int i = 0; i < cache.Listeners.Length; i++)
            cache.Listeners[i].enabled = enabled;

        for (int i = 0; i < cache.EventSystems.Length; i++)
            cache.EventSystems[i].enabled = enabled;
    }
}

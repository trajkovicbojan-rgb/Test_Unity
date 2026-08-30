using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

public sealed class NetworkService : Singleton<NetworkService>
{
    public IEnumerator DownloadText(string url, Action<string> onSuccess, Action<string> onError = null)
    {
        using UnityWebRequest request = UnityWebRequest.Get(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            onError?.Invoke(request.error);
            yield break;
        }

        onSuccess?.Invoke(request.downloadHandler.text);
    }

    public IEnumerator DownloadJson<T>(string url, Action<T> onSuccess, Action<string> onError = null) where T : class
    {
        yield return DownloadText(url,
            text =>
            {
                T data = JsonUtility.FromJson<T>(text);
                if (data == null)
                {
                    onError?.Invoke($"Failed to parse JSON into {typeof(T).Name}.");
                    return;
                }

                onSuccess?.Invoke(data);
            },
            onError);
    }

    public IEnumerator DownloadTexture(string url, Action<Texture2D> onSuccess, Action<string> onError = null)
    {
        using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            onError?.Invoke(request.error);
            yield break;
        }

        onSuccess?.Invoke(DownloadHandlerTexture.GetContent(request));
    }

    public IEnumerator DownloadTextures(
        IReadOnlyDictionary<string, string> urlByKey,
        Action<Dictionary<string, Texture2D>> onSuccess,
        Action<string, string> onItemError = null)
    {
        var textures = new Dictionary<string, Texture2D>();

        if (urlByKey == null)
        {
            onSuccess?.Invoke(textures);
            yield break;
        }

        foreach (var entry in urlByKey)
        {
            if (string.IsNullOrEmpty(entry.Key) || string.IsNullOrEmpty(entry.Value))
                continue;

            if (textures.ContainsKey(entry.Key))
                continue;

            yield return DownloadTexture(entry.Value,
                texture => textures[entry.Key] = texture,
                error => onItemError?.Invoke(entry.Key, error));
        }

        onSuccess?.Invoke(textures);
    }
}

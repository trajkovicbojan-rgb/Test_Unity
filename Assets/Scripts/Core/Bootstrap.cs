using UnityEngine;

public sealed class Bootstrap : MonoBehaviour
{
    [SerializeField] private string firstScene = "MainMenu";

    private void Start()
    {
        InitializeSystems();
        GameSceneManager.Instance.LoadSceneAsync(firstScene);
    }

    private void InitializeSystems()
    {
        // GameManager.Instance.Initialize();
        // SaveManager.Instance.Initialize();
        // AudioManager.Instance.Initialize();
    }
}
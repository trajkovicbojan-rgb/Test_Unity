using UnityEditor;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private string aceScene;
    [SerializeField] private string magicScene;
    [SerializeField] private string flameScene;

    public void GoToAceOfShadowsScene()
    {
        GameSceneManager.Instance.LoadSceneAsync(aceScene);
    }

    public void GoToMagicWordsScene()
    {
        GameSceneManager.Instance.LoadSceneAsync(magicScene);
    }

    public void GoToPhoenixFlameScene()
    {
        GameSceneManager.Instance.LoadSceneAsync(flameScene);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
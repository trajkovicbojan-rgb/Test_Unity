using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueActor : MonoBehaviour
{
    [SerializeField] private RawImage avatarImage;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private TextMeshProUGUI nameText;

    public void SetAvatar(Texture texture)
    {
        if (avatarImage == null) return;

        avatarImage.texture = texture;
        avatarImage.enabled = texture != null;
    }

    public void SetDialogue(string speakerName, string text)
    {
        if (nameText != null)
        {
            nameText.color = Color.black;
            nameText.text = speakerName;
        }

        if (dialogueText != null)
        {
            dialogueText.color = Color.black;
            dialogueText.text = text;
        }
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }
}

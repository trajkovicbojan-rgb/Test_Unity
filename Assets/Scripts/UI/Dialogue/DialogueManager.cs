using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class DialogueManager : MonoBehaviour
{
    private const string API_URL = "https://private-624120-softgamesassignment.apiary-mock.com/v3/magicwords";

    [SerializeField] private DialogueActor actorLeft;
    [SerializeField] private DialogueActor actorRight;

    private readonly Dictionary<string, string> emojiMap = new Dictionary<string, string>
    {
        { "{satisfied}", "😊" },
        { "{intrigued}", "🤔" },
        { "{neutral}", "😐" },
        { "{laughing}", "😂" },
        { "{affirmative}", "👍" },
        { "{win}", "🏆" }
    };

    private readonly Dictionary<string, Texture2D> avatarTextures = new Dictionary<string, Texture2D>();
    private readonly Dictionary<string, string> avatarPositions = new Dictionary<string, string>();

    private List<DialogueEntry> dialogueEntries = new List<DialogueEntry>();
    private int currentIndex = -1;
    private bool isReady;

    void Start()
    {
        if (actorLeft != null) actorLeft.Hide();
        if (actorRight != null) actorRight.Hide();

        StartCoroutine(LoadDialogueData());
    }

    void Update()
    {
        if (!isReady) return;

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            AdvanceDialogue();
        }
    }

    private IEnumerator LoadDialogueData()
    {
        MagicWordsData data = null;
        string fetchError = null;

        yield return NetworkService.Instance.DownloadJson<MagicWordsData>(
            API_URL,
            result => data = result,
            error => fetchError = error);

        if (!string.IsNullOrEmpty(fetchError))
        {
            Debug.LogError("Failed to fetch dialogue: " + fetchError);
            yield break;
        }

        if (data.dialogue == null)
        {
            Debug.LogError("Failed to parse dialogue data.");
            yield break;
        }

        dialogueEntries = data.dialogue;
        yield return LoadAvatars(data.avatars);

        isReady = true;
        AdvanceDialogue();
    }

    private IEnumerator LoadAvatars(List<Avatar> avatars)
    {
        if (avatars == null) yield break;

        var avatarUrls = new Dictionary<string, string>();

        foreach (var avatar in avatars)
        {
            if (string.IsNullOrEmpty(avatar.name)) continue;

            if (!string.IsNullOrEmpty(avatar.position) && !avatarPositions.ContainsKey(avatar.name))
                avatarPositions[avatar.name] = avatar.position.ToLowerInvariant();

            if (!string.IsNullOrEmpty(avatar.url) && !avatarUrls.ContainsKey(avatar.name))
                avatarUrls[avatar.name] = avatar.url;
        }

        yield return NetworkService.Instance.DownloadTextures(
            avatarUrls,
            textures =>
            {
                foreach (var entry in textures)
                    avatarTextures[entry.Key] = entry.Value;
            },
            (avatarName, error) => Debug.LogWarning($"Failed to load avatar for {avatarName}: {error}"));
    }

    private void AdvanceDialogue()
    {
        currentIndex++;

        if (currentIndex >= dialogueEntries.Count)
        {
            if (actorLeft) actorLeft.Hide();
            if (actorRight) actorRight.Hide();
            isReady = false;
            return;
        }

        ShowEntry(dialogueEntries[currentIndex]);
    }

    private void ShowEntry(DialogueEntry entry)
    {
        string processedText = ReplaceEmojis(entry.text);
        bool useLeft = IsLeftPosition(entry.name);

        DialogueActor activeActor = useLeft ? actorLeft : actorRight;
        DialogueActor inactiveActor = useLeft ? actorRight : actorLeft;

        if (inactiveActor)
            inactiveActor.Hide();

        if (!activeActor) return;

        avatarTextures.TryGetValue(entry.name, out Texture2D texture);
        activeActor.SetAvatar(texture);
        activeActor.SetDialogue(entry.name, processedText);
        activeActor.Show();
    }

    private bool IsLeftPosition(string speakerName)
    {
        if (avatarPositions.TryGetValue(speakerName, out string position))
            return position == "left";

        return true;
    }

    private string ReplaceEmojis(string text)
    {
        foreach (var emoji in emojiMap)
            text = text.Replace(emoji.Key, emoji.Value);

        return text;
    }
}
using System;
using System.Collections.Generic;

[Serializable]
public struct DialogueEntry
{
    public string name;
    public string text;
}

[Serializable]
public struct Avatar
{
    public string name;
    public string url;
    public string position;
}

[Serializable]
public class MagicWordsData
{
    public List<DialogueEntry> dialogue;
    public List<Avatar> avatars;
}

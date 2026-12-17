using System;

[Serializable]
public sealed class DialogueData
{
    public string Text;
    public float TimeForChars = 0.1f;
    public bool CanSkip = true;
}
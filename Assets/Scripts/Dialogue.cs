using System;      
using UnityEngine;
/// <summary>
/// this is the class that houses all of the UI that will have text displayed
/// </summary>
[Serializable]
public class Dialogue
{ 
    [TextArea(2,4)] public string DialogueText;//the area that displays the story
    public bool IsMakingChoice;
    [Header("Options")]
    public Option DialogueOptionA;//the dialogue for button A
    public Option DialogueOptionB;//the dialogue for button B
    public Option DialogueOptionC;//the dialogue for buttn C
}
[Serializable]
public class Option
{
    [TextArea(2,4)] public string OptionText; 
    public int Damage;
    public int GainCoin;
}
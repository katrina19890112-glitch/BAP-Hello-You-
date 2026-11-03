using Ink.Runtime;
using System;
using UnityEngine;

public class JaugeListener 
{
    public void StartListening(Story story)
    {
        story.variablesState.variableChangedEvent += VarableChanged;
    }

    public void StopListening(Story story)
    {
        story.variablesState.variableChangedEvent -= VarableChanged;
    }   

    private void VarableChanged(string name, Ink.Runtime.Object value)
    {
        Debug.Log($"Variable changed: {name} = {value}");
    }
}

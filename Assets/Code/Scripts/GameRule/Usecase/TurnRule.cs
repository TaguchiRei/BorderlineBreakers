using System;
using UnityEngine;

[Serializable]
public class TurnRule : IUpdateRule
{
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;
    [SerializeField] private int _turnLimit = 15;

    [SerializeField] private InputDispatcher _inputDispatcher;

    [SerializeReference, SubclassSelector] private TimeRule _timeRule;


    public void StartGame()
    {
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Stop()
    {
    }

    public void Update()
    {
    }
}
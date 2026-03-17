using System;
using UnityEngine;

[Serializable]
public class DeckRule : IRule
{
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;
    [SerializeField] private int _handCount;
    [SerializeField] private HandManager _handManager;
    [SerializeField] private DeckDatabase _database;
    
    private bool _player1Turn = false;

    public void StartGame()
    {
        _player1Turn = !_player1Turn;
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Stop()
    {
        throw new NotImplementedException();
    }
}
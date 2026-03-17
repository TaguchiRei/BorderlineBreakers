using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DeckRule
{
    [SerializeField] private int _handCount;
    [SerializeField] private HandManager _handManager;
    [SerializeField] private DeckDatabase _database;

    private List<CardData> _player1Deck = new();
    private List<CardData> _player2Deck = new();

    private bool _player1Turn = false;

    public void StartGame()
    {
        _player1Deck = new(_database.cards);
        _player2Deck = new(_database.cards);
        _player1Turn = !_player1Turn;
        
    }

    public void Stop()
    {
    }

    public void OnNextTurn()
    {
        _player1Turn = !_player1Turn;
        if (_player1Turn)
        {
            
        }
    }
}
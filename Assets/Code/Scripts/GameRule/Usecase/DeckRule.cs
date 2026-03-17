using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DeckRule
{
    [SerializeField] private int _handCount;
    [SerializeField] private DeckDatabase _database;

    [SerializeField] private CardHandRule _handRule;

    private List<CardData> _player1Deck = new();
    private List<CardData> _player2Deck = new();

    private bool _player1Turn = false;

    public void StartGame()
    {
        _player1Deck = new(_database.cards);
        _player2Deck = new(_database.cards);
        Debug.Log($"_player1Deck.Count: {_player1Deck.Count} _player2Deck.Count: {_player2Deck.Count}");
        _player1Turn = !_player1Turn;
        OnNextTurn();
    }

    public void Stop()
    {
    }

    public void EndTurn()
    {
        _handRule.Stop();
    }

    public void OnNextTurn()
    {
        _player1Turn = !_player1Turn;
        _handRule.CurrentDeck = _player1Turn ? _player1Deck.ToArray() : _player2Deck.ToArray();
        _handRule.StartGame();
    }
}
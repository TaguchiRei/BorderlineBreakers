using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DeckRule
{
    public bool Player1Turn = false;
    public Color Player1Color = Color.red;
    public Color Player2Color = Color.blue;

    [SerializeField] private int _handCount;
    [SerializeField] private DeckDatabase _database;

    [SerializeField] private CardHandRule _handRule;

    private List<CardData> _player1Deck = new();
    private List<CardData> _player2Deck = new();


    public void StartGame()
    {
        _player1Deck = new(_database.cards);
        _player2Deck = new(_database.cards);
        Debug.Log($"_player1Deck.Count: {_player1Deck.Count} _player2Deck.Count: {_player2Deck.Count}");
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
        _handRule.CurrentDeck = Player1Turn ? _player1Deck : _player2Deck;
        _handRule.Color = Player1Turn ? Player1Color : Player2Color;
        _handRule.StartGame();
    }
}
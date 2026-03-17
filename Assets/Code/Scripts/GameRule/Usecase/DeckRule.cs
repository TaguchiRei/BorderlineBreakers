using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DeckRule : IDeckRule
{
    public bool Player1Turn = false;
    public Color Player1Color = Color.red;
    public Color Player2Color = Color.blue;

    [SerializeField] private int _handCount;
    [SerializeField] private DeckDatabase _database;

    [SerializeField] private CardHandRule _handRule;

    private List<CardData> _player1Deck = new();
    private List<CardData> _player2Deck = new();

    private List<CardData> _player1Used = new();
    private List<CardData> _player2Used = new();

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

    public CardData GetCardInHand(int id)
    {
        return Player1Turn ? _player1Deck[id] : _player2Deck[id];
    }

    public void RemoveToDeck(int id)
    {
        if (Player1Turn)
        {
            _player1Used.Add(_player1Deck[id]);
            _player1Deck.RemoveAt(id);
        }
        else
        {
            _player2Used.Add(_player2Deck[id]);
            _player2Deck.RemoveAt(id);
        }
    }

    public void ReturnToDeck(CardData cardData, ColorState owner)
    {
        if (owner == ColorState.Player1)
        {
            _player1Deck.Add(cardData);
            _player1Used.Remove(cardData);
        }
        else if (owner == ColorState.Player2)
        {
            _player2Deck.Add(cardData);
            _player2Used.Remove(cardData);
        }
    }
}

public interface IDeckRule
{
    CardData GetCardInHand(int id);
    void RemoveToDeck(int id);
    void ReturnToDeck(CardData cardData, ColorState owner);
}
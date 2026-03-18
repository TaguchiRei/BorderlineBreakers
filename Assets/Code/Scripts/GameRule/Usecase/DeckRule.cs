using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class DeckRule : IDeckRule
{
    public bool CanGenerateBomb { get; set; }
    public bool NextTurnHalfHand { get; set; } = false;

    public int TurnCount = 0;
    public bool Player1Turn = false;
    public Color Player1Color = Color.red;
    public Color Player2Color = Color.blue;

    [SerializeField] private DeckDatabase _database;

    [SerializeField] private CardHandRule _handRule;
    
    [SerializeField] private int _minBombGenerateTiming = 5;


    [SerializeField, Range(0, 100)] private int _bombGeneratePercent;
    [SerializeField] private int _absoluteGenerateTiming;
    [SerializeField] private int _absoluteGenerateTimingHerd;

    private List<CardData> _player1Deck = new();
    private List<CardData> _player2Deck = new();

    private List<CardData> _player1Used = new();
    private List<CardData> _player2Used = new();

    private IBoard _board;

    private int _inGameAbsoluteGenerateTiming;
    private TitleManager.Difficulty _difficulty;

    public void StartGame(TitleManager.Difficulty difficulty)
    {
        _difficulty = difficulty;
        _inGameAbsoluteGenerateTiming =
            difficulty == TitleManager.Difficulty.Normal
                ? _inGameAbsoluteGenerateTiming = _absoluteGenerateTiming
                : _inGameAbsoluteGenerateTiming;
        ServiceLocator.Instance.Get(out _board);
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
        _handRule.HalfHand = NextTurnHalfHand;
        NextTurnHalfHand = false;

        if (CanGenerateBomb)
        {
            // 不利側のターン且つ
            if (Player1Turn && _board.BorderOrigin < 0 ||
                !Player1Turn && _board.BorderOrigin > 0)
            {
                if (_handRule.GenerateBomb ||
                    Random.Range(0, 100) > _bombGeneratePercent ||
                    TurnCount >= _inGameAbsoluteGenerateTiming)
                {
                    _handRule.GenerateBomb = true;
                }
                else
                {
                    _handRule.GenerateBomb = false;
                }
            }
            else
            {
                _handRule.GenerateBomb = false;
            }
        }
        else
        {
            _handRule.GenerateBomb = false;
        }

        _handRule.StartGame(_difficulty);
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
    public bool CanGenerateBomb { get; set; }
    CardData GetCardInHand(int id);
    void RemoveToDeck(int id);
    void ReturnToDeck(CardData cardData, ColorState owner);
}
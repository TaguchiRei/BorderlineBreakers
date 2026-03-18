using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class CardHandRule : IRule
{
    public List<CardData> CurrentDeck;
    public Color Color;

    /// <summary>
    /// trueのとき、このターンの手札枚数を半減する。
    /// StartGame()内で消費後、自動でfalseにリセットされる。
    /// </summary>
    public bool HalfHand = false;

    [SerializeField] private InputDispatcher input;
    [SerializeField] private HandManager handManager;
    [SerializeField] private DeckDatabase deckDatabase;

    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;

    public bool GenerateBomb = false;

    public void StartGame(TitleManager.Difficulty difficulty)
    {
        // シャッフル
        for (int i = CurrentDeck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (CurrentDeck[i], CurrentDeck[j]) = (CurrentDeck[j], CurrentDeck[i]);
        }

        List<CardData> handDeck = HalfHand
            ? CurrentDeck.GetRange(0, 2)
            : CurrentDeck;
        HalfHand = false;

        if (GenerateBomb)
        {
            handManager.GenerateCardBomb(handDeck, Color);
        }
        else
        {
            handManager.GenerateCard(handDeck, Color);
        }

        input.EnableInput();
    }

    public void Pause()
    {
    }

    public void Resume()
    {
    }

    public void Stop()
    {
        handManager.ClearHand();
        input.DisableInput();
    }
}
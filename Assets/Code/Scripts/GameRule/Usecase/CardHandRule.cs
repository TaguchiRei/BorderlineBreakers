using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;


[Serializable]
public class CardHandRule : IRule
{
    public List<CardData> CurrentDeck;
    public Color Color;

    [SerializeField] private InputDispatcher input;

    [SerializeField] private HandManager handManager;

    [SerializeField] private DeckDatabase deckDatabase;

    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;

    public bool GenerateBomb = false;

    public void StartGame()
    {
        for (int i = CurrentDeck.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            (CurrentDeck[i], CurrentDeck[j]) = (CurrentDeck[j], CurrentDeck[i]);
        }

        if (GenerateBomb)
        {
            handManager.GenerateCardBomb(CurrentDeck, Color);
        }
        else
        {
            handManager.GenerateCard(CurrentDeck, Color);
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
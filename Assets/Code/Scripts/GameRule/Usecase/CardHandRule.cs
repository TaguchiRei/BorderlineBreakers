using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;


[Serializable]
public class CardHandRule : IRule
{
    public CardData[] CurrentDeck;

    [SerializeField] private InputDispatcher input;

    [SerializeField] private HandManager handManager;

    [SerializeField] private DeckDatabase deckDatabase;

    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;

    public void StartGame()
    {
        for (int i = CurrentDeck.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            (CurrentDeck[i], CurrentDeck[j]) = (CurrentDeck[j], CurrentDeck[i]);
        }

        handManager.GenerateCard(CurrentDeck);
        input.EnableInput();
    }

    public void Pause()
    {
        throw new NotImplementedException();
    }

    public void Resume()
    {
        throw new NotImplementedException();
    }

    public void Stop()
    {
        handManager.ClearHand();
        input.DisableInput();
    }
}
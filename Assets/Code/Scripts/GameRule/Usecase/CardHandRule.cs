using System;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;


[Serializable]
public class CardHandRule : IRule
{
    [SerializeField]
    private InputDispatcher input;

    [SerializeField]
    private HandManager handManager;
    
    [SerializeField]
    private DeckDatabase deckDatabase;
    
    public RuleState State { get; }
    public event Action<RuleState> OnGameEndAction;
    
    public void StartGame()
    {
        //TODO: このallCardsを現在プレイヤーの手札 - 盤面上に置かれているカードに置き換える
        var allCards = deckDatabase.GetRandomDeckTemplate().cards;
        
        for (int i = allCards.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            (allCards[i], allCards[j]) = (allCards[j], allCards[i]);
        }

        const int MAX_HAND_SIZE = 4;
        handManager.GenerateCard(allCards.Take(MAX_HAND_SIZE));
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

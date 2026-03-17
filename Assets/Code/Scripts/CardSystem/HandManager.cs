using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField]
    private CardInstance cardInstancePrefab;
    
    [SerializeField]
    private DeckDatabase deckDatabase;

    private void Start()
    {
        var deck = deckDatabase.GetRandomDeckTemplate();
        GenerateCard(deck.cards);
    }

    public void GenerateCard(CardData[] cards)
    {
        foreach (var card in cards)
        {
            var cardInstance = Instantiate(cardInstancePrefab, transform);
            cardInstance.Init(card);
        }
    }
}

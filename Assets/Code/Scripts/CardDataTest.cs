using UnityEngine;

public class CardDataTest : MonoBehaviour
{
    [SerializeField]
    private DeckDatabase deckDatabase;

    [SerializeField]
    private HandManager HandManager;

    private void Start()
    {
        //HandManager.GenerateCard(deckDatabase.GetRandomDeckTemplate().cards);
    }
}

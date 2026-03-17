using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField]
    private CardInstance cardInstancePrefab;

    public void GenerateCard(IEnumerable<CardData> cards)
    {
        foreach (var card in cards)
        {
            var cardInstance = Instantiate(cardInstancePrefab, transform);
            cardInstance.Init(card);
        }
    }
    
    public void ClearHand()
    {
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }
    }
}

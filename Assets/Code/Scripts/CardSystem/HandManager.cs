using System;
using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField]
    private CardInstance cardInstancePrefab;

    private void Start()
    {
        var gridLayoutGroup = GetComponent<UnityEngine.UI.GridLayoutGroup>();
        if (gridLayoutGroup != null)
        {
            var rectTransform = cardInstancePrefab.GetComponent<RectTransform>();
            gridLayoutGroup.cellSize = new Vector2(rectTransform.rect.width, rectTransform.rect.height);
        }
    }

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

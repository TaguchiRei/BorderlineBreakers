using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [SerializeField]
    private CardInstance cardInstancePrefab;

    [SerializeField]
    private GameObject cardSlotPrefab;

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
            var cardSlot = Instantiate(cardSlotPrefab, transform);
            var cardInstance = Instantiate(cardInstancePrefab, cardSlot.transform);
            
            //TODO: プレイヤーの色に応じて色を変える（仮に赤色で初期化）
            cardInstance.Init(card, Color.red);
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

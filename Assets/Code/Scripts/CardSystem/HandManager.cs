using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UsefulTools.AutoGenerate;

public class HandManager : MonoBehaviour
{
    [SerializeField] private CardInstance cardInstancePrefab;
    [SerializeField] private BombInstance _bombInstancePrefab;

    [SerializeField] private GameObject cardSlotPrefab;

    private const int MAX_HAND_SIZE = 4;
    private readonly Transform[] _cardSlots = new Transform[MAX_HAND_SIZE];
    private readonly CardInstance[] _cardInstances = new CardInstance[MAX_HAND_SIZE];
    private BombInstance _bomb;

    private IDeckRule _deckRule;

    [ContextMenu("Validate Grid Layout")]
    private void ValidateGridLayout()
    {
        // カードスロットのサイズをカードインスタンスのサイズに合わせる
        var gridLayoutGroup = GetComponent<UnityEngine.UI.GridLayoutGroup>();
        if (gridLayoutGroup != null)
        {
            var rectTransform = cardSlotPrefab.GetComponent<RectTransform>();
            gridLayoutGroup.cellSize = new Vector2(rectTransform.rect.width, rectTransform.rect.height);
        }
    }

    private void GenerateCardSlots()
    {
        foreach (var slot in transform.GetComponentsInChildren<Transform>())
        {
            if (slot != transform)
            {
                Destroy(slot.gameObject);
            }
        }

        for (int i = 0; i < MAX_HAND_SIZE; i++)
        {
            _cardSlots[i] = Instantiate(cardSlotPrefab, transform).transform;
        }
    }

    public void GenerateCard(List<CardData> cards, Color color)
    {
        SoundManager.Instance.PlaySE(SEType.OpenCard);
        if (_cardSlots[0] == null)
        {
            GenerateCardSlots();
        }

        for (int i = 0; i < MAX_HAND_SIZE; i++)
        {
            if (i >= cards.Count || _cardSlots[i] == null) continue;

            var cardInstance = Instantiate(cardInstancePrefab, _cardSlots[i]);
            _cardInstances[i] = cardInstance;

            //プレイヤーの色に応じて色を変える
            var card = (i < cards.Count()) ? cards.ElementAt(i) : null;

            cardInstance.Init(card, i, color);
        }
    }

    public void GenerateCardBomb(List<CardData> cards, Color color)
    {
        if (_cardSlots[0] == null)
        {
            GenerateCardSlots();
        }

        for (int i = 0; i < MAX_HAND_SIZE - 1; i++)
        {
            if (i >= cards.Count || _cardSlots[i] == null) continue;

            Debug.Log($"カード生成: {cards.ElementAt(i).CardName}");
            var cardInstance = Instantiate(cardInstancePrefab, _cardSlots[i]);
            _cardInstances[i] = cardInstance;

            //プレイヤーの色に応じて色を変える
            var card = (i < cards.Count()) ? cards.ElementAt(i) : null;

            cardInstance.Init(card, i, color);
        }

        Debug.Log("ボム生成");

        _bomb = Instantiate(_bombInstancePrefab, _cardSlots[MAX_HAND_SIZE - 1]);
    }

    public void ClearHand()
    {
        foreach (var cardInstance in _cardInstances)
        {
            if (cardInstance == null) continue;
            Destroy(cardInstance.gameObject);
        }

        if (_bomb != null)
        {
            Destroy(_bomb.gameObject);
        }
    }
}
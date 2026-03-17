using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardInstance : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    private Image cardImage;

    [SerializeField]
    private Text cardText;

    [SerializeField]
    private GridLayoutGroup cardPaintArea;

    [SerializeField]
    private GameObject cellPrefab;
    
    [SerializeField]
    private Ease ease = Ease.InOutSine;
    
    [SerializeField]
    private float scaleDuration = 0.25f;
    
    [SerializeField]
    private float hoverScale = 1.1f;

    public void Init(CardData cardData)
    {
        cardImage.sprite = cardData.CardDesign;
        cardText.text = cardData.CardName;
        var grid = cardData.grid;
        cardPaintArea.constraintCount = grid.width;
        for (int i = 0; i < grid.width * grid.height; i++)
        {
            var cell = Instantiate(cellPrefab, cardPaintArea.transform);
            int x = i % grid.width;
            int y = i / grid.width;
            cell.GetComponent<Image>().color = grid.Get(x, y) ? Color.black : Color.white;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.DOScale(Vector3.one * hoverScale, scaleDuration).SetEase(ease);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.DOScale(Vector3.one, scaleDuration).SetEase(ease);
    }
}
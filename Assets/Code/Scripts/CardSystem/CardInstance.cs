using UnityEngine;
using UnityEngine.UI;

public class CardInstance : MonoBehaviour
{
    [SerializeField]
    private Image cardImage;

    [SerializeField]
    private Text cardText;

    [SerializeField]
    private GridLayoutGroup cardPaintArea;

    [SerializeField]
    private GameObject cellPrefab;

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
}
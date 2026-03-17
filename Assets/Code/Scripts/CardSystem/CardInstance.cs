using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardInstance : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IPointerUpHandler, IDragHandler
{
    [SerializeField]
    private Image cardImage;

    [SerializeField]
    private Text cardText;

    [SerializeField]
    private GridLayoutGroup cardPaintArea;

    [SerializeField]
    private GameObject cellPrefab;

    [Header("ホバー時の設定")]
    [SerializeField]
    private Ease ease = Ease.InOutSine;

    [SerializeField]
    private float scaleDuration = 0.25f;

    [SerializeField]
    private float hoverScale = 1.1f;

    [Header("ドラック＆ドロップの設定")]
    [SerializeField]
    private float returnDuration = 0.3f;

    [SerializeField]
    private Ease returnEase = Ease.OutBack;

    private RectTransform _rectTransform;
    private Canvas _canvas;
    private CanvasGroup _canvasGroup;
    private Image[,] _tiles;
    private Transform _originalParent;
    private int _originalIndex;
    private Tweener returnTween;

    private void Awake()
    {
        _rectTransform = GetComponent<RectTransform>();
        _canvas = GetComponentInParent<Canvas>();
        _canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Init(CardData cardData, Color color = default)
    {
        cardImage.sprite = cardData.CardDesign;
        cardText.text = cardData.CardName;
        var grid = cardData.grid;
        cardPaintArea.constraintCount = grid.width;
        _tiles = new Image[grid.width, grid.height];
        for (int i = 0; i < grid.width * grid.height; i++)
        {
            var cell = Instantiate(cellPrefab, cardPaintArea.transform);
            int x = i % grid.width;
            int y = i / grid.width;
            _tiles[x, y] = cell.GetComponent<Image>();
        }
        SetTileColor(cardData, color, Color.clear);
    }

    private void SetTileColor(CardData cardData, Color mainColor, Color subColor)
    {
        var grid = cardData.grid;
        for (int i = 0; i < grid.width * grid.height; i++)
        {
            int x = i % grid.width;
            int y = i / grid.width;
            _tiles[x, y].color = grid.Get(x, y) ? mainColor : subColor;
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

    public void OnPointerDown(PointerEventData eventData)
    {
        // 元の親とインデックスを記憶
        //TODO: カードがドラックされた時、見た目をプレビュー表示に変える
        _originalParent = transform.parent;
        transform.SetParent(_canvas.transform);

        returnTween?.Kill();

        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        //TODO: フィールド上にカードが移動された時、プレビューをスナップする
        _rectTransform.anchoredPosition += eventData.delta / _canvas.scaleFactor;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_canvasGroup != null)
            _canvasGroup.blocksRaycasts = true;

        //TODO: ドロップ先に配置可能かどうかを判定して、配置可能ならドロップ先のGridに移動、配置不可能なら元の位置に戻す
        ReturnToOrigin();
    }

    private void ReturnToOrigin()
    {
        Vector3 targetWorldPos = _originalParent.position;

        returnTween = transform
            .DOMove(targetWorldPos, returnDuration)
            .SetEase(returnEase)
            .OnComplete(() =>
            {
                // アニメーション完了後にGridに戻す
                transform.SetParent(_originalParent);
            });
    }

    private void OnDestroy()
    {
        returnTween?.Kill();
    }
}
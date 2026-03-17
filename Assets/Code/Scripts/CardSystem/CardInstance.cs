using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class CardInstance : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IPointerUpHandler, IDragHandler
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Image cardBackImage;
    [SerializeField] private Text cardText;
    [SerializeField] private GridLayoutGroup cardPaintArea;
    [SerializeField] private GameObject tilePrefab;

    [Header("表示アニメーションの設定")] [SerializeField]
    private float openDuration = 0.6f;

    [SerializeField] private Ease openEase = Ease.InOutSine;

    [Header("ホバー時の設定")] [SerializeField] private Ease hoverEase = Ease.InOutSine;
    [SerializeField] private float hoverDuration = 0.25f;
    [SerializeField] private float hoverScale = 1.1f;

    [SerializeField] private Color _canDropColor = Color.green;
    [SerializeField] private Color _cantDropColor = Color.black;

    [Header("ドラック＆ドロップの設定")] [SerializeField]
    private Ease returnEase = Ease.OutBack;

    [SerializeField] private float returnDuration = 0.3f;

    private TurnState _currentTurn;
    private RectTransform _rectTransform;
    private Transform _originalParent;
    private CanvasGroup _canvasGroup;
    private CanvasGroup _cardWindowGroup;
    private Canvas _canvas;
    private CardData _cardData;
    private Tweener returnTween;

    private IBoard _iBoardInstance;

    private bool _isDragging;
    private bool _canDrop;

    // --- キャッシュ系 ---
    private readonly List<RaycastResult> _raycastResults = new();
    private PointerEventData _pointerData;

    private GridTile[] _previewTiles;
    private readonly List<GridTile> _lastPreviewTiles = new();
    private readonly List<(GridTile, bool)> _colorTiles = new();

    private static readonly Vector2Int[] CheckPositions =
    {
        new(0, 0),
        new(0, 1),
        new(0, -1),
        new(-1, 0),
        new(1, 0)
    };

    private void Awake()
    {
        _canvas = GetComponentInParent<Canvas>();
        _rectTransform = GetComponent<RectTransform>();
        _canvasGroup = GetComponent<CanvasGroup>();
        _cardWindowGroup = cardPaintArea.GetComponent<CanvasGroup>();

        _pointerData = new PointerEventData(EventSystem.current);
    }

    private void Start()
    {
        ToggleInteraction(false);
    }

    private void ToggleInteraction(bool enable)
    {
        _canvasGroup.blocksRaycasts = enable;
        _canvasGroup.interactable = enable;
    }

    public void Init(CardData cardData, Color color = default)
    {
        ServiceLocator.Instance.Get<ITurnManagement>(out var turn);
        ServiceLocator.Instance.Get(out _iBoardInstance);

        _currentTurn = turn.CurrentTurn;
        _cardData = cardData;

        cardImage.sprite = cardData.CardDesign;
        cardText.text = cardData.CardName;

        var grid = cardData.grid;
        cardPaintArea.constraintCount = grid.width;

        var cardWindow = new Image[grid.width, grid.height];

        for (int i = 0; i < grid.width * grid.height; i++)
        {
            var cell = Instantiate(tilePrefab, cardPaintArea.transform);
            int x = i % grid.width;
            int y = i / grid.width;
            cardWindow[x, y] = cell.GetComponent<Image>();
        }

        SetTileColor(cardWindow, cardData, color, Color.clear);
        FlipY();
    }

    private void FlipY()
    {
        _rectTransform.DOKill(true);
        _rectTransform.localEulerAngles = new Vector3(0f, 180f, 0f);

        _rectTransform
            .DORotate(Vector3.zero, openDuration)
            .SetEase(openEase)
            .OnUpdate(() =>
            {
                float y = _rectTransform.localEulerAngles.y;
                cardBackImage.enabled = y > 90f && y < 270f;
            })
            .OnComplete(() => ToggleInteraction(true));
    }

    private static void SetTileColor(Image[,] images, CardData cardData, Color mainColor, Color subColor)
    {
        var grid = cardData.grid;

        for (int i = 0; i < grid.width * grid.height; i++)
        {
            int x = i % grid.width;
            int y = i / grid.width;
            images[x, y].color = grid.Get(x, y) ? mainColor : subColor;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_isDragging) return;
        transform.DOScale(Vector3.one * hoverScale, hoverDuration).SetEase(hoverEase);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_isDragging) return;
        transform.DOScale(Vector3.one, hoverDuration).SetEase(hoverEase);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isDragging = true;

        _canvasGroup.DOFade(0f, 0.1f).SetEase(Ease.InSine);
        _cardWindowGroup.DOFade(0.25f, 0.1f).SetEase(Ease.InSine);

        _originalParent = transform.parent;
        transform.SetParent(_canvas.transform);

        returnTween?.Kill();
        ToggleInteraction(false);
    }

    public void OnDrag(PointerEventData eventData)
    {
        _pointerData.position = eventData.position;

        _raycastResults.Clear();
        EventSystem.current.RaycastAll(_pointerData, _raycastResults);

        if (_raycastResults.Count > 0 &&
            _raycastResults[0].gameObject.TryGetComponent<GridTile>(out var gridTile))
        {
            if (_previewTiles == null)
            {
                _previewTiles = gridTile.transform.parent.GetComponentsInChildren<GridTile>();
            }

            // 前回のプレビューをクリア
            foreach (var tile in _lastPreviewTiles)
            {
                tile.TogglePreview(false, Color.clear);
            }

            _lastPreviewTiles.Clear();

            var gridPos = gridTile.GridPosition;

            bool canDrop = false;
            bool outside = false;

            _colorTiles.Clear();

            for (int x = 0; x < _cardData.grid.width; x++)
            {
                for (int y = 0; y < _cardData.grid.height; y++)
                {
                    int boardX = gridPos.x + x;
                    int boardY = gridPos.y + y;

                    if (boardX >= _iBoardInstance.GridSize.x || boardY >= _iBoardInstance.GridSize.y)
                    {
                        outside = true;
                        continue;
                    }

                    var grid = _previewTiles[boardX + boardY * _iBoardInstance.GridSize.x];
                    bool hasTile = _cardData.grid.Get(x, y);

                    _colorTiles.Add((grid, hasTile));

                    if (!hasTile || canDrop) continue;
                    foreach (var offset in CheckPositions)
                    {
                        int checkX = boardX + offset.x;
                        int checkY = boardY + offset.y;

                        // 範囲チェック
                        if (checkX < 0 || checkY < 0 ||
                            checkX >= _iBoardInstance.GridSize.x ||
                            checkY >= _iBoardInstance.GridSize.y)
                        {
                            continue;
                        }

                        if (_iBoardInstance.BoardState[checkX, checkY].ToString() == _currentTurn.ToString())
                        {
                            canDrop = true;
                            break; 
                        }
                    }
                }
            }

            _canDrop = canDrop & !outside;

            var color = _canDrop ? _canDropColor : _cantDropColor;

            foreach (var (tile, hasTile) in _colorTiles)
            {
                tile.TogglePreview(hasTile, hasTile ? color : Color.clear);
                if (hasTile) _lastPreviewTiles.Add(tile);
            }
        }

        var pos = _rectTransform.anchoredPosition;
        pos += eventData.delta / _canvas.scaleFactor;
        _rectTransform.anchoredPosition = pos;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;

        foreach (var tile in _lastPreviewTiles)
        {
            tile.TogglePreview(false, Color.clear);
        }

        _lastPreviewTiles.Clear();

        _canvasGroup.DOFade(1f, 0.1f).SetEase(Ease.InSine);
        _cardWindowGroup.DOFade(1f, 0.1f).SetEase(Ease.InSine);
        transform.DOScale(Vector3.one, hoverDuration).SetEase(hoverEase);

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
                transform.SetParent(_originalParent);
                ToggleInteraction(true);
            });
    }

    private void OnDestroy()
    {
        returnTween?.Kill();
    }
}
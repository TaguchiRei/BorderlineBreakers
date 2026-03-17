using System.Collections.Generic;
using DG.Tweening;
using TMPro;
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
    private ITurnManagement _turnManagement;

    private ShapeRotate _shapeRotate = ShapeRotate.None;
    private bool _isDragging;
    private bool _canDrop;
    private int _cardId;

    private GridTile[,] _previewTiles;
    private readonly List<GridTile> _lastPreviewTiles = new();
    private readonly List<(GridTile, bool)> _colorTiles = new();

    public void SetRotation(ShapeRotate rotation)
    {
        _shapeRotate = rotation;
    }

    public void SetRotation(bool is180)
    {
        _shapeRotate = is180 ? ShapeRotate.RotateR180 : ShapeRotate.None;
    }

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

    public void Init(CardData cardData, int cardId, Color color = default)
    {
        _cardId = cardId;
        ServiceLocator.Instance.Get(out _iBoardInstance);
        ServiceLocator.Instance.Get(out _turnManagement);

        _currentTurn = _turnManagement.CurrentTurn;
        _cardData = cardData;

        // 2Pの場合は180度回転させる
        SetRotation(_currentTurn == TurnState.Player2);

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

        // ワールド座標を維持したままCanvasへ
        transform.SetParent(_canvas.transform, true);

        returnTween?.Kill();
        ToggleInteraction(false);

        if (_previewTiles == null)
        {
            _previewTiles = _iBoardInstance.GetAllTiles();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        // ワールド座標で移動
        Vector3 worldPos = _rectTransform.position;
        worldPos += (Vector3)(eventData.delta / _canvas.scaleFactor);
        _rectTransform.position = worldPos;

        if (_previewTiles == null) return;

        Vector3 centerPos = _rectTransform.TransformPoint(_rectTransform.rect.center);

        GridTile nearestTile = null;
        float minDist = float.MaxValue;

        int width = _iBoardInstance.GridSize.x;
        int height = _iBoardInstance.GridSize.y;

        // 最近傍タイル探索
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                var tile = _previewTiles[x, y];
                var rect = tile.GetComponent<RectTransform>();
                Vector3 tilePos = rect.TransformPoint(rect.rect.center);

                float dist = (tilePos - centerPos).sqrMagnitude;

                if (dist < minDist)
                {
                    minDist = dist;
                    nearestTile = tile;
                }
            }
        }

        if (nearestTile == null) return;

        // 前回プレビュークリア
        foreach (var tile in _lastPreviewTiles)
        {
            tile.TogglePreview(false, Color.clear);
        }

        _lastPreviewTiles.Clear();

        var gridPos = nearestTile.GridPosition;

        bool canDrop = false;
        bool outside = false;
        bool partiallyOnSide = false;
        int borderY = _iBoardInstance.BorderHeight;

        _colorTiles.Clear();

        // 中心基準オフセット
        Vector2Int rotatedSize = GetRotatedSize();
        int offsetX = rotatedSize.x / 2;
        int offsetY = rotatedSize.y / 2;

        for (int x = 0; x < rotatedSize.x; x++)
        {
            for (int y = 0; y < rotatedSize.y; y++)
            {
                int boardX = gridPos.x + x - offsetX;
                int boardY = gridPos.y + y - offsetY;

                // 負方向も含めた範囲チェック
                if (boardX < 0 || boardY < 0 ||
                    boardX >= _iBoardInstance.GridSize.x ||
                    boardY >= _iBoardInstance.GridSize.y)
                {
                    bool hasTileOutside = GetRotatedGridValue(x, y);
                    if (hasTileOutside) outside = true;
                    continue;
                }

                var grid = _previewTiles[boardX, boardY];
                bool hasTile = GetRotatedGridValue(x, y);

                _colorTiles.Add((grid, hasTile));

                if (!hasTile) continue;

                // ボーダー制限チェック: 少なくとも1マスは自陣側(またはボーダーライン上)にあること
                if (_currentTurn == TurnState.Player1)
                {
                    if (boardY <= borderY) partiallyOnSide = true;
                }
                else
                {
                    if (boardY >= borderY) partiallyOnSide = true;
                }

                if (canDrop) continue;

                //タイルが存在し、まだcanDropがfalseの場合
                foreach (var offset in CheckPositions)
                {
                    int checkX = boardX + offset.x;
                    int checkY = boardY + offset.y;

                    //オフセットをかけた位置が範囲外ならスキップ
                    if (checkX < 0 || checkY < 0 ||
                        checkX >= _iBoardInstance.GridSize.x ||
                        checkY >= _iBoardInstance.GridSize.y)
                    {
                        continue;
                    }

                    //オフセットをかけた位置が同じ色だったらcanDropをtrueにする
                    if (_iBoardInstance.BoardState[checkX, checkY].ToString() == _currentTurn.ToString())
                    {
                        canDrop = true;
                        break;
                    }
                }
            }
        }

        _canDrop = canDrop & !outside & partiallyOnSide;

        var color = _canDrop ? _canDropColor : _cantDropColor;

        foreach (var (tile, hasTile) in _colorTiles)
        {
            tile.TogglePreview(hasTile, hasTile ? color : Color.clear);
            if (hasTile)
            {
                _lastPreviewTiles.Add(tile);
            }
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;

        if (_canDrop)
        {
            Debug.Log("Drop");
            List<Vector2Int> paintTilePositions = new();
            foreach (var tile in _lastPreviewTiles)
            {
                tile.TogglePreview(false, Color.clear);
                paintTilePositions.Add(tile.GridPosition);
            }

            _turnManagement.SetCard(paintTilePositions, _cardId);
        }
        else
        {
            foreach (var tile in _lastPreviewTiles)
            {
                tile.TogglePreview(false, Color.clear);
            }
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

    private bool GetRotatedGridValue(int x, int y)
    {
        int w = _cardData.grid.width;
        int h = _cardData.grid.height;

        switch (_shapeRotate)
        {
            case ShapeRotate.None:
                return _cardData.grid.Get(x, y);
            case ShapeRotate.RotateR90:
                // x' = y, y' = h - 1 - x
                return _cardData.grid.Get(y, h - 1 - x);
            case ShapeRotate.RotateR180:
                // x' = w - 1 - x, y' = h - 1 - y
                return _cardData.grid.Get(w - 1 - x, h - 1 - y);
            case ShapeRotate.RotateR270:
                // x' = w - 1 - y, y' = x
                return _cardData.grid.Get(w - 1 - y, x);
            default:
                return _cardData.grid.Get(x, y);
        }
    }

    private Vector2Int GetRotatedSize()
    {
        if (_shapeRotate == ShapeRotate.RotateR90 || _shapeRotate == ShapeRotate.RotateR270)
        {
            return new Vector2Int(_cardData.grid.height, _cardData.grid.width);
        }

        return new Vector2Int(_cardData.grid.width, _cardData.grid.height);
    }
}
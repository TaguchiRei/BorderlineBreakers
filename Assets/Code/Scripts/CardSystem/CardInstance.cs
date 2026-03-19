using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UsefulTools.AutoGenerate;

[RequireComponent(typeof(CanvasGroup))]
public class CardInstance : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler,
    IPointerUpHandler, IDragHandler
{
    [SerializeField] private Image cardImage;
    [SerializeField] private Image cardBackImage;
    [SerializeField] private TMP_Text cardText;
    [SerializeField] private GridLayoutGroup cardPaintArea;
    [SerializeField] private GameObject tilePrefab;

    [Header("表示アニメーションの設定")] [SerializeField]
    private float openDuration = 0.6f;

    [SerializeField] private float openDelay = 0.2f;
    [SerializeField] private Ease openEase = Ease.InOutSine;

    [Header("ホバー時の設定")] [SerializeField] private Ease hoverEase = Ease.InOutSine;
    [SerializeField] private float hoverDuration = 0.25f;
    [SerializeField] private float hoverScale = 1.1f;

    [SerializeField] private Color _canDropColor = Color.green;
    [SerializeField] private Color _cantDropColor = Color.black;
    [SerializeField] private Color _discardColor = Color.black;

    [Header("ドラック＆ドロップの設定")] [SerializeField]
    private Ease returnEase = Ease.OutBack;

    [SerializeField] private float returnDuration = 0.3f;

    [Header("特殊効果の設定")] [SerializeField] private int _uniqueActionCount;

    private TurnState _currentTurn;
    private RectTransform _rectTransform;
    private Transform _originalParent;
    private CanvasGroup _canvasGroup;
    private CanvasGroup _cardWindowGroup;
    private Canvas _canvas;
    private CardData _cardData;
    private Tweener _returnTween;
    private TileEffect _tileEffect;

    private IBoard _iBoardInstance;
    private ITurnManagement _turnManagement;

    private ShapeRotate _shapeRotate = ShapeRotate.None;
    private bool _isDragging;
    private bool _canDrop;
    private int _cardId;
    private int _uniqueActionCounter;

    private GridTile[,] _previewTiles;

    // (タイル, 有効マスか, 破棄マスか)
    private readonly List<(GridTile tile, bool hasTile, bool isDiscard)> _colorTiles = new();

    // (タイル, 破棄マスか)
    private readonly List<(GridTile tile, bool isDiscard)> _lastPreviewTiles = new();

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
        ServiceLocator.Instance.Get(out _tileEffect);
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

        SetRotation(_currentTurn == TurnState.Player2);

        // cardImage.sprite = cardData.CardDesign;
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
            .SetDelay(openDelay)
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
        transform.SetParent(_canvas.transform, true);

        _returnTween?.Kill();
        ToggleInteraction(false);

        if (_previewTiles == null)
        {
            _previewTiles = _iBoardInstance.GetAllTiles();
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector3 worldPos = _rectTransform.position;
        worldPos += (Vector3)(eventData.delta / _canvas.scaleFactor);
        _rectTransform.position = worldPos;

        if (_previewTiles == null) return;

        Vector3 centerPos = _rectTransform.TransformPoint(_rectTransform.rect.center);

        GridTile nearestTile = null;
        float minDist = float.MaxValue;

        int width = _iBoardInstance.GridSize.x;
        int height = _iBoardInstance.GridSize.y;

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

        foreach (var (tile, _) in _lastPreviewTiles)
            tile.TogglePreview(false, Color.clear);
        _lastPreviewTiles.Clear();

        var gridPos = nearestTile.GridPosition;

        bool canDrop = false;
        bool outside = false;
        int borderY = _iBoardInstance.BorderOriginHeight;

        ColorState myColor = _currentTurn == TurnState.Player1
            ? ColorState.Player1
            : ColorState.Player2;


        Vector2Int rotatedSize = GetRotatedSize();
        int offsetX = rotatedSize.x / 2;
        int offsetY = rotatedSize.y / 2;

        _colorTiles.Clear();

        for (int x = 0; x < rotatedSize.x; x++)
        {
            for (int y = 0; y < rotatedSize.y; y++)
            {
                int boardX = gridPos.x + x - offsetX;
                int boardY = gridPos.y + y - offsetY;

                if (boardX < 0 || boardY < 0 ||
                    boardX >= _iBoardInstance.GridSize.x ||
                    boardY >= _iBoardInstance.GridSize.y)
                {
                    if (GetRotatedGridValue(x, y)) outside = true;
                    continue;
                }

                var grid = _previewTiles[boardX, boardY];
                bool hasTile = GetRotatedGridValue(x, y);

                if (!hasTile)
                {
                    _colorTiles.Add((grid, false, false));
                    continue;
                }

                // ボーダーを越えたマスは破棄
                bool isDiscard = _iBoardInstance.IsFlipped
                    ? (_currentTurn == TurnState.Player1 ? boardY > borderY : boardY < borderY)
                    : (_currentTurn == TurnState.Player1 ? boardY < borderY : boardY > borderY);

                _colorTiles.Add((grid, true, isDiscard));

                // 破棄マスでない場合のみ隣接・重なり判定
                if (!isDiscard && !canDrop)
                {
                    foreach (var offset in CheckPositions)
                    {
                        int checkX = boardX + offset.x;
                        int checkY = boardY + offset.y;

                        if (checkX < 0 || checkY < 0 ||
                            checkX >= _iBoardInstance.GridSize.x ||
                            checkY >= _iBoardInstance.GridSize.y)
                            continue;

                        if (_iBoardInstance.BoardState[checkX, checkY] == myColor)
                            canDrop = true;
                    }
                }
            }
        }

        // 設置可否: 隣接OK & グリッド外なし & ボーダー行に1マス以上触れている
        _canDrop = canDrop && !outside;

        foreach (var (tile, hasTile, isDiscard) in _colorTiles)
        {
            if (!hasTile)
            {
                tile.TogglePreview(false, Color.clear);
                continue;
            }

            // 破棄マス → _discardColor（黒）
            // 自陣マス → 置ける状態なら _canDropColor（緑）、置けないなら _cantDropColor（黒）
            Color previewColor = isDiscard
                ? _discardColor
                : (_canDrop ? _canDropColor : _cantDropColor);

            tile.TogglePreview(true, previewColor);
            _lastPreviewTiles.Add((tile, isDiscard));
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        _isDragging = false;

        if (_canDrop)
        {
            SoundManager.Instance.PlaySE(SEType.PlaceBlock);
            List<Vector2Int> paintTilePositions = new();
            foreach (var (tile, isDiscard) in _lastPreviewTiles)
            {
                tile.TogglePreview(false, Color.clear);
                if (!isDiscard)
                {
                    paintTilePositions.Add(tile.GridPosition);
                }
                else
                {
                    _turnManagement.CountDiscardedTiles();
                    _tileEffect?.PlayEffect(tile.GetComponent<RectTransform>().position);
                }
            }

            _lastPreviewTiles.Clear();

            // Destroy前にトゥイーンをすべて止める
            _returnTween?.Kill();
            DOTween.Kill(gameObject); // このGameObjectに紐づく全トゥイーンをKill

            _turnManagement.SetCard(paintTilePositions, _cardId);
            Destroy(gameObject); // Destroyはここだけ・最後に
            return; // ← 以降の処理（Fade等）をスキップ
        }

        // _canDrop == false のときのみ元に戻す
        foreach (var (tile, _) in _lastPreviewTiles)
            tile.TogglePreview(false, Color.clear);

        _lastPreviewTiles.Clear();

        _canvasGroup.DOFade(1f, 0.1f).SetEase(Ease.InSine);
        _cardWindowGroup.DOFade(1f, 0.1f).SetEase(Ease.InSine);
        transform.DOScale(Vector3.one, hoverDuration).SetEase(hoverEase);

        ReturnToOrigin();
    }

    private void ReturnToOrigin()
    {
        Vector3 targetWorldPos = _originalParent.position;

        _returnTween = transform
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
        _returnTween?.Kill();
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
                return _cardData.grid.Get(y, h - 1 - x);
            case ShapeRotate.RotateR180:
                return _cardData.grid.Get(w - 1 - x, h - 1 - y);
            case ShapeRotate.RotateR270:
                return _cardData.grid.Get(w - 1 - y, x);
            default:
                return _cardData.grid.Get(x, y);
        }
    }

    private Vector2Int GetRotatedSize()
    {
        if (_shapeRotate == ShapeRotate.RotateR90 || _shapeRotate == ShapeRotate.RotateR270)
            return new Vector2Int(_cardData.grid.height, _cardData.grid.width);
        return new Vector2Int(_cardData.grid.width, _cardData.grid.height);
    }
}
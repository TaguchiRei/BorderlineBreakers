using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

[Serializable]
public class BoardSurfaceRule : IBoard
{
    public Vector2Int GridSize => _gridSize;
    public ColorState[,] BoardState => _colorStates;

    private List<PlacedCard> _placedCards = new();
    private int[,] _occupancyGrid;
    private int _nextInstanceId = 1;

    public int BorderHeight => -_borderHeight + _gridSize.y / 2;

    public GridTile[,] GetAllTiles() => _board;

    public int Result => _borderHeight;

    [HideInInspector] public Color DefaultColor = Color.white;
    [HideInInspector] public Color Player1Color = Color.red;
    [HideInInspector] public Color Player2Color = Color.blue;

    [Header("GridSetting & RotationSettings")] [SerializeField]
    private Vector2Int _gridSize;

    [SerializeField] private GameObject _tilePrefab;
    [SerializeField] private GridLayoutGroup _gridPanel;
    [SerializeField] private Ease _ease = Ease.OutBack;
    [SerializeField] private float _rotateDuration = 0.5f;

    [Header("BorderLineSetting"), SerializeField]
    private RectTransform _borderLineRect;

    [SerializeField] private float _borderMoveDuration;
    [SerializeField] private Ease _borderEase = Ease.OutBack;
    [SerializeField] private RectTransform _rotationRect;
    [SerializeField] private RectTransform _rotationPanel;

    private GridTile[,] _board;
    private ColorState[,] _colorStates;
    private Sequence _currentSequence;

    private int _borderHeight;
    private Vector2 _borderBasePosition;
    private float _borderMoveLength;

    public void Start()
    {
        if (_gridSize.y % 2 == 0)
        {
            Debug.LogError("Grid size のYは奇数でなければいけません");
            _gridSize = new(_gridSize.x, _gridSize.y + 1);
        }

        _board = new GridTile[_gridSize.x, _gridSize.y];
        _colorStates = new ColorState[_gridSize.x, _gridSize.y];
        _occupancyGrid = new int[_gridSize.x, _gridSize.y];
        _gridPanel.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        _gridPanel.constraintCount = _gridSize.x;

        for (int y = 0; y < _gridSize.y; y++)
        {
            for (int x = 0; x < _gridSize.x; x++)
            {
                var obj = Object.Instantiate(_tilePrefab, _gridPanel.transform);
                _board[x, y] = obj.GetComponent<GridTile>();
                _board[x, y].GridPosition = new Vector2Int(x, y);
            }
        }

        ServiceLocator.Instance.Register<IBoard>(this);

        LayoutRebuilder.ForceRebuildLayoutImmediate(_rotationPanel);

        var upper = _board[0, 0].gameObject.GetComponent<RectTransform>().anchoredPosition.y;
        var lower = _board[0, 1].gameObject.GetComponent<RectTransform>().anchoredPosition.y;

        _borderMoveLength = Mathf.Abs(upper - lower);
        _borderBasePosition = _borderLineRect.anchoredPosition;

        // ★デバッグログ
        Debug.Log($"[Board Init] upper={upper} lower={lower} borderMoveLength={_borderMoveLength} borderBasePos={_borderBasePosition} BorderHeight={BorderHeight}");
    }

    public void RegisterPlacedCard(ColorState owner, CardData card, List<Vector2Int> positions)
    {
        var placedCard = new PlacedCard
        {
            InstanceId = _nextInstanceId++,
            CardData = card,
            CoveredPositions = new List<Vector2Int>(positions),
            Owner = owner
        };
        _placedCards.Add(placedCard);

        foreach (var pos in positions)
        {
            _occupancyGrid[pos.x, pos.y] = placedCard.InstanceId;
            ChangeColor(pos, owner);
        }
    }

    public void CheckAndRemoveCards(IDeckRule deckRule)
    {
        List<PlacedCard> toRemove = new();

        foreach (var card in _placedCards)
        {
            bool shouldRemove = false;

            // 仕様6: 完全被覆チェック
            bool isCovered = true;
            foreach (var pos in card.CoveredPositions)
            {
                if (_occupancyGrid[pos.x, pos.y] == card.InstanceId)
                {
                    isCovered = false;
                    break;
                }
            }

            if (isCovered) shouldRemove = true;

            // 仕様5: 自陣外チェック
            if (!shouldRemove)
            {
                int borderY = BorderHeight;
                bool allOutside = true;

                foreach (var pos in card.CoveredPositions)
                {
                    if (card.Owner == ColorState.Player1)
                    {
                        if (pos.y >= borderY) { allOutside = false; break; }
                    }
                    else if (card.Owner == ColorState.Player2)
                    {
                        if (pos.y <= borderY) { allOutside = false; break; }
                    }
                }

                if (allOutside) shouldRemove = true;
            }

            if (shouldRemove) toRemove.Add(card);
        }

        foreach (var card in toRemove)
        {
            deckRule.ReturnToDeck(card.CardData, card.Owner);
            RemovePlacedCard(card);
        }
    }

    private void RemovePlacedCard(PlacedCard card)
    {
        _placedCards.Remove(card);
        foreach (var pos in card.CoveredPositions)
        {
            if (_occupancyGrid[pos.x, pos.y] == card.InstanceId)
            {
                _occupancyGrid[pos.x, pos.y] = 0;
                ChangeColor(pos, ColorState.None);
            }
        }
    }

    public bool MoveBorder(bool isUp)
    {
        if (isUp)
        {
            if ((_gridSize.y / 2) - 1 > _borderHeight)
                _borderHeight++;
            else
                return false;
        }
        else
        {
            if (-(_gridSize.y / 2) + 1 < _borderHeight)
                _borderHeight--;
            else
                return false;
        }

        float targetY = _borderBasePosition.y + (_borderMoveLength * _borderHeight);
        Vector2 targetPos = new Vector2(_borderLineRect.anchoredPosition.x, targetY);
        _borderLineRect.DOAnchorPos(targetPos, _borderMoveDuration).SetEase(_borderEase);

        // ★デバッグログ
        Debug.Log($"[MoveBorder] isUp={isUp} _borderHeight={_borderHeight} BorderHeight={BorderHeight} targetY={targetY}");

        return true;
    }

    public void TurnChange(TurnState state, Action onComplete = null)
    {
        if (_currentSequence != null && _currentSequence.IsActive())
            _currentSequence.Complete();

        float currentZ = _rotationRect.localEulerAngles.z;
        float targetBase = (state == TurnState.Player1) ? 0f : 180f;
        float delta = (targetBase - currentZ + 360f) % 360f;
        var targetZ = currentZ + delta;

        _currentSequence = DOTween.Sequence();
        _currentSequence.Join(
            _rotationRect.DOLocalRotate(new Vector3(0, 0, targetZ), _rotateDuration, RotateMode.FastBeyond360)
        ).SetEase(_ease);
        _currentSequence.Join(
            _rotationRect.DOScale(1.5f, _rotateDuration / 2).SetLoops(2, LoopType.Yoyo)
        ).SetEase(_ease);

        if (onComplete != null)
            _currentSequence.OnComplete(() => onComplete());
    }

    public void ChangeColor(Vector2Int position, ColorState colorState)
    {
        _colorStates[position.x, position.y] = colorState;

        switch (colorState)
        {
            case ColorState.None:
                _board[position.x, position.y].ChangeColor(DefaultColor);
                break;
            case ColorState.Player1:
                _board[position.x, position.y].ChangeColor(Player1Color);
                break;
            case ColorState.Player2:
                _board[position.x, position.y].ChangeColor(Player2Color);
                break;
        }
    }

    public ColorState GetMostTouchPlayer()
    {
        var checkHeight = (_gridSize.y / 2) - _borderHeight;
        var counter = 0;
        for (int i = 0; i < _gridSize.x; i++)
        {
            if (_colorStates[i, checkHeight] == ColorState.Player1) counter++;
            else if (_colorStates[i, checkHeight] == ColorState.Player2) counter--;
        }
        return counter switch { 0 => ColorState.None, > 0 => ColorState.Player1, < 0 => ColorState.Player2 };
    }

    public void ClearColor() { }
}

public interface IBoard
{
    Vector2Int GridSize { get; }
    ColorState[,] BoardState { get; }
    int BorderHeight { get; }
    GridTile[,] GetAllTiles();
}

public enum ColorState
{
    None = 0,
    Player1 = 1,
    Player2 = 2,
}
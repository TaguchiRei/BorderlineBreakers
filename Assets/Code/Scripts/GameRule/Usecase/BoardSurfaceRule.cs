using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using UsefulTools.AutoGenerate;
using Object = UnityEngine.Object;

[Serializable]
public class BoardSurfaceRule : IBoard
{
    public Vector2Int GridSize => _gridSize;
    public ColorState[,] BoardState => _colorStates;

    private List<PlacedCard> _placedCards = new();
    private int[,] _occupancyGrid;
    private int _nextInstanceId = 1;

    public int BorderOriginHeight => -_borderHeight + _gridSize.y / 2;
    public int BorderOrigin => _borderHeight;
    public bool IsFlipped => _isFlipped;

    public GridTile[,] GetAllTiles() => _board;
    public int Result => _borderHeight;

    [HideInInspector]
    public Color DefaultColor = Color.white;

    [HideInInspector]
    public Color Player1Color = Color.red;

    [HideInInspector]
    public Color Player2Color = Color.blue;

    public int NextBorderMoveBonus = 1;

    [Header("GridSetting & RotationSettings")]
    [SerializeField]
    private Vector2Int _gridSize;

    [SerializeField]
    private GameObject _tilePrefab;

    [SerializeField]
    private GridLayoutGroup _gridPanel;

    [SerializeField]
    private Ease _ease = Ease.OutBack;

    [SerializeField]
    private float _rotateDuration = 0.5f;

    [Header("BorderLineSetting")]
    [SerializeField]
    private RectTransform _borderLineRect;

    [SerializeField]
    private float _borderMoveDuration;

    [SerializeField]
    private Ease _borderEase = Ease.OutBack;

    [SerializeField]
    private RectTransform _rotationRect;

    [SerializeField]
    private RectTransform _rotationPanel;

    private GridTile[,] _board;
    private ColorState[,] _colorStates;
    private Sequence _currentSequence;

    private int _borderHeight;
    private bool _isFlipped = false;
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

            if (!shouldRemove)
            {
                int borderY = BorderOriginHeight;
                bool allOutside = true;

                foreach (var pos in card.CoveredPositions)
                {
                    if (card.Owner == ColorState.Player1)
                    {
                        bool inTerritory = _isFlipped ? pos.y <= borderY : pos.y >= borderY;
                        if (inTerritory)
                        {
                            allOutside = false;
                            break;
                        }
                    }
                    else if (card.Owner == ColorState.Player2)
                    {
                        bool inTerritory = _isFlipped ? pos.y >= borderY : pos.y <= borderY;
                        if (inTerritory)
                        {
                            allOutside = false;
                            break;
                        }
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

    public void ReleaseAllCards(IDeckRule deckRule)
    {
        var allCards = new List<PlacedCard>(_placedCards);

        foreach (var card in allCards)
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

    public bool MoveBorder(bool isUp, ref Sequence sequence)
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
        sequence.Append(_borderLineRect.DOAnchorPos(targetPos, _borderMoveDuration).SetEase(_borderEase).OnStart(() =>
            SoundManager.Instance.PlaySE(SEType.MoveBorder)));

        return true;
    }

    public void TurnChange(TurnState state, Sequence seq, Action onComplete = null)
    {
        if (_currentSequence != null && _currentSequence.IsActive())
            _currentSequence.Complete();

        float currentZ = _rotationRect.localEulerAngles.z;
        float targetBase = (state == TurnState.Player1) ? 0f : 180f;
        float delta = (targetBase - currentZ + 360f) % 360f;
        var targetZ = currentZ + delta;

        SoundManager.Instance.PlaySE(SEType.RotateGrid);
        _currentSequence = seq;
        _currentSequence.Append(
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

    public ColorState GetMostTouchPlayer(int p1, int p2)
    {
        var checkHeight = (_gridSize.y / 2) - _borderHeight;
        var counter = 0;
        bool check = false;
        for (int i = 0; i < _gridSize.x; i++)
        {
            if (_colorStates[i, checkHeight] == ColorState.Player1)
            {
                counter++;
                check = true;
            }
            else if (_colorStates[i, checkHeight] == ColorState.Player2)
            {
                counter--;
                check = true;
            }
        }

        //お互いに触れていない場合は計算に含めない
        if (check)
        {
            counter += p1 / 2;
            counter -= p2 / 2;
        }

        return counter switch { 0 => ColorState.None, > 0 => ColorState.Player1, < 0 => ColorState.Player2 };
    }

    public (int, int) GetBorderColorCount()
    {
        var red = 0;
        var blue = 0;
        var checkHeight = (_gridSize.y / 2) - _borderHeight;

        for (int i = 0; i < _gridSize.x; i++)
        {
            if (_colorStates[i, checkHeight] == ColorState.Player1) red++;
            else if (_colorStates[i, checkHeight] == ColorState.Player2) blue++;
        }
        
        return (red, blue);
    }

    public int ClearColor()
    {
        int count = 0;
        for (int x = 0; x < _gridSize.x; x++)
        {
            for (int y = 0; y < _gridSize.y; y++)
            {
                if (_colorStates[x, y] == ColorState.Player1 || _colorStates[x, y] == ColorState.Player2)
                {
                    _colorStates[x, y] = ColorState.None;
                    count++;
                }
            }
        }

        return count;
    }

    // -------------------------------------------------------
    // 特殊効果メソッド群
    // -------------------------------------------------------

    /// <summary>
    /// 指定プレイヤーの最前列（ボーダーに最も近い行）のY座標を返す。
    /// IsFlipped を考慮して検索方向を切り替える。
    /// 該当するマスがなければ -1 を返す。
    /// </summary>
    private int GetFrontLineY(ColorState owner)
    {
        int borderY = BorderOriginHeight;

        // 反転していない時: Player1は上(borderY以上)、Player2は下(borderY以下)
        // 反転している時:   Player1は下(borderY以下)、Player2は上(borderY以上)
        bool searchUp = (owner == ColorState.Player1) != _isFlipped;

        if (searchUp)
        {
            for (int y = borderY; y < _gridSize.y; y++)
            for (int x = 0; x < _gridSize.x; x++)
                if (_colorStates[x, y] == owner)
                    return y;
        }
        else
        {
            for (int y = borderY; y >= 0; y--)
            for (int x = 0; x < _gridSize.x; x++)
                if (_colorStates[x, y] == owner)
                    return y;
        }

        return -1;
    }

    /// <summary>
    /// 指定プレイヤーの最前列からN行をNoneにする。
    /// lineCount > 0 : 最前列からボーダー方向（相手側）へN行
    /// lineCount < 0 : 最前列から自陣奥方向へN行
    /// 両陣地の一番奥の行は消去不可。
    /// </summary>
    /// <param name="owner">対象プレイヤー</param>
    /// <param name="lineCount">消去行数。正=相手方向、負=自陣奥方向</param>
    /// <param name="halfClear">trueのとき半分のみ消去</param>
    /// <param name="clearRight">halfClear=trueのとき、trueなら右半分・falseなら左半分</param>
    public void ClearFrontLines(ColorState owner, int lineCount, bool halfClear = false, bool clearRight = false)
    {
        if (lineCount == 0) return;

        // 通常時: Player1は上(y大)が自陣、Player2は下(y小)が自陣
        // IsFlipped時: 逆
        bool selfIsUp = (owner == ColorState.Player1) != _isFlipped;

        // 自陣の一番奥（消去不可）
        int selfBackLimit = selfIsUp ? _gridSize.y - 1 : 0;
        // 相手陣の一番奥（消去不可）
        int enemyBackLimit = selfIsUp ? 0 : _gridSize.y - 1;

        // 最前列（ボーダーに最も近い行）
        int frontY = GetFrontLineY(owner);
        if (frontY < 0) return;

        // 進行方向の決定
        // lineCount > 0 → ボーダー方向（相手側）へ進む
        // lineCount < 0 → 自陣奥方向へ進む
        int towardEnemy = selfIsUp ? -1 : 1; // ボーダー方向
        int towardSelf = selfIsUp ? 1 : -1; // 自陣奥方向
        int stepDir = lineCount > 0 ? towardEnemy : towardSelf;

        // 消去不可の限界行
        int backLimit = lineCount > 0 ? enemyBackLimit : selfBackLimit;

        // X範囲
        int startX = (halfClear && clearRight) ? _gridSize.x / 2 : 0;
        int endX = (halfClear && !clearRight) ? _gridSize.x / 2 : _gridSize.x;

        int steps = Mathf.Abs(lineCount);
        int y = frontY;

        for (int i = 0; i < steps; i++)
        {
            // 範囲外・消去不可行チェック
            if (y < 0 || y >= _gridSize.y) break;
            if (y == backLimit) break;

            for (int x = startX; x < endX; x++)
            {
                if (_colorStates[x, y] == ColorState.None) continue;
                _occupancyGrid[x, y] = 0;
                ChangeColor(new Vector2Int(x, y), ColorState.None);
            }

            y += stepDir;
        }
    }

    /// <summary>
    /// a == 2: 自身の最前列の右半分 or 左半分をNoneにする
    /// </summary>
    public void ClearHalfFrontLine(ColorState self, bool clearRight)
    {
        int frontY = GetFrontLineY(self);
        if (frontY < 0) return;

        int half = _gridSize.x / 2;
        int startX = clearRight ? half : 0;
        int endX = clearRight ? _gridSize.x : half;

        for (int x = startX; x < endX; x++)
        {
            if (_colorStates[x, frontY] == ColorState.None) continue;
            _occupancyGrid[x, frontY] = 0;
            ChangeColor(new Vector2Int(x, frontY), ColorState.None);
        }
    }

    /// <summary>
    /// a == 4: 盤面を上下反転する。
    /// colorStates・occupancyGrid・PlacedCardの座標を全て上下反転する。
    /// Owner・色の種類はそのまま、位置だけが入れ替わる。
    /// </summary>
    public void FlipBoardVertical()
    {
        // 1. colorStates と occupancyGrid を上下スワップ
        for (int y = 0; y < _gridSize.y / 2; y++)
        {
            int mirrorY = _gridSize.y - 1 - y;
            for (int x = 0; x < _gridSize.x; x++)
            {
                (_colorStates[x, y], _colorStates[x, mirrorY])
                    = (_colorStates[x, mirrorY], _colorStates[x, y]);

                (_occupancyGrid[x, y], _occupancyGrid[x, mirrorY])
                    = (_occupancyGrid[x, mirrorY], _occupancyGrid[x, y]);
            }
        }

        // 2. PlacedCard の座標を上下反転
        foreach (var card in _placedCards)
        {
            for (int i = 0; i < card.CoveredPositions.Count; i++)
            {
                var pos = card.CoveredPositions[i];
                card.CoveredPositions[i] = new Vector2Int(pos.x, _gridSize.y - 1 - pos.y);
            }
        }

        // 3. ボーダーの位置を反転
        _borderHeight = -_borderHeight;

        // 4. 反転フラグをトグル
        _isFlipped = !_isFlipped;

        // 5. ボーダーラインのビジュアルを更新
        float targetY = _borderBasePosition.y + (_borderMoveLength * _borderHeight);
        _borderLineRect.anchoredPosition = new Vector2(_borderLineRect.anchoredPosition.x, targetY);

        // 6. ビジュアルを全再描画
        for (int y = 0; y < _gridSize.y; y++)
        for (int x = 0; x < _gridSize.x; x++)
            ChangeColor(new Vector2Int(x, y), _colorStates[x, y]);
    }
}

public interface IBoard
{
    Vector2Int GridSize { get; }
    ColorState[,] BoardState { get; }
    int BorderOriginHeight { get; }
    int BorderOrigin { get; }
    bool IsFlipped { get; }
    GridTile[,] GetAllTiles();
    (int, int) GetBorderColorCount();
}

public enum ColorState
{
    None = 0,
    Player1 = 1,
    Player2 = 2,
}